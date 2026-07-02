using Microsoft.AspNetCore.Mvc;
using HotelBooking_2.Data;
using HotelBooking_2.Models;
using System.Diagnostics;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Concurrent; 
using System;
using System.Threading; 
using Microsoft.EntityFrameworkCore; 

namespace HotelBooking_2.Controllers
{
    public class PerformanceController : Controller
    {
        private readonly HotelBookingContext _context;

        public PerformanceController(HotelBookingContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            ViewBag.GuestCount = _context.Guests.Count();
            return View();
        }

        // ЗАВДАННЯ 3: Генерація 100 000 записів
        [HttpPost]
        public async Task<IActionResult> GenerateData()
        {
            int targetCount = 100000;
            int currentCount = _context.Guests.Count();

            if (currentCount < targetCount)
            {
                int needed = targetCount - currentCount;
                var newGuests = new List<Guest>();
                
                for (int i = 0; i < needed; i++)
                {
                    newGuests.Add(new Guest
                    {
                        Name = $"TestGuest_{Guid.NewGuid().ToString().Substring(0, 8)}",
                        Phone = $"000{i}"
                    });

                    if (newGuests.Count >= 5000)
                    {
                        await _context.Guests.AddRangeAsync(newGuests);
                        await _context.SaveChangesAsync();
                        newGuests.Clear();
                    }
                }
                if (newGuests.Any())
                {
                    await _context.Guests.AddRangeAsync(newGuests);
                    await _context.SaveChangesAsync();
                }
            }

            TempData["Message"] = $"База даних тепер містить {_context.Guests.Count()} записів гостей.";
            return RedirectToAction("Index");
        }

        // ЗАВДАННЯ 5: Очищення
        [HttpPost]
        public IActionResult ClearData()
        {
            
            _context.Database.ExecuteSqlRaw("DELETE FROM Guests WHERE Name LIKE 'TestGuest%'");

            TempData["Message"] = "Тестові дані видалено.";
            return RedirectToAction("Index");
        }

        // === ЗАПУСК ТЕСТІВ ===
        [HttpPost]
        public IActionResult RunTests()
        {
            // 1. Завантажуємо дані в RAM 
            var allGuests = _context.Guests.AsNoTracking().ToList();
            var results = new List<TestResultViewModel>();
            var sw = new Stopwatch();

            // --- 1. Послідовний (Sequential LINQ) ---
            sw.Start();
            var seqResult = allGuests.Where(g => g.Name.Contains("a") && g.Phone.Contains("1")).ToList();
            sw.Stop();
           
            results.Add(new TestResultViewModel { Method = "1. Послідовний (LINQ)", Time = sw.ElapsedTicks, FoundCount = seqResult.Count });

            // --- 2. Паралельний (PLINQ) - Default ---
            sw.Restart();
            var plinqResult = allGuests.AsParallel().Where(g => g.Name.Contains("a") && g.Phone.Contains("1")).ToList();
            sw.Stop();
            results.Add(new TestResultViewModel { Method = "2. Паралельний (PLINQ Default)", Time = sw.ElapsedTicks, FoundCount = plinqResult.Count });

            // --- 3. PLINQ з обмеженням ядер (2, 4, 6, 8) ---
            int[] coreCounts = { 2, 4, 6, 8 };
            foreach (var cores in coreCounts)
            {
                sw.Restart();
                var pResult = allGuests.AsParallel()
                    .WithDegreeOfParallelism(cores) 
                    .Where(g => g.Name.Contains("a") && g.Phone.Contains("1"))
                    .ToList();
                sw.Stop();
                results.Add(new TestResultViewModel { Method = $"3. PLINQ ({cores} ядра)", Time = sw.ElapsedTicks, FoundCount = pResult.Count });
            }

            // --- 4. TPL (Parallel.ForEach) ---
            sw.Restart();
            var tplBag = new ConcurrentBag<Guest>();
            Parallel.ForEach(allGuests, guest =>
            {
                if (guest.Name.Contains("a") && guest.Phone.Contains("1"))
                {
                    tplBag.Add(guest);
                }
            });
            sw.Stop();
          
            results.Add(new TestResultViewModel { Method = "4. TPL (Parallel.ForEach)", Time = sw.ElapsedTicks, FoundCount = tplBag.Count });

            // --- 5. Task-based (Багатопотоковість через Tasks) ---
            sw.Restart();
            var taskBag = new ConcurrentBag<Guest>();
            var tasks = new List<Task>();
            int taskCount = Environment.ProcessorCount; 
            if (taskCount == 0) taskCount = 1; 
            int batchSize = allGuests.Count / taskCount;

            for (int i = 0; i < taskCount; i++)
            {
                int start = i * batchSize;
                int end = (i == taskCount - 1) ? allGuests.Count : start + batchSize;

                
                tasks.Add(Task.Run(() =>
                {
                    for (int j = start; j < end; j++)
                    {
                       
                        var guest = allGuests[j];
                        if (guest.Name.Contains("a") && guest.Phone.Contains("1"))
                            taskBag.Add(guest);
                    }
                }));
            }
            Task.WaitAll(tasks.ToArray()); 
            sw.Stop();
            results.Add(new TestResultViewModel { Method = $"5. Task-based ({taskCount} tasks)", Time = sw.ElapsedTicks, FoundCount = taskBag.Count });

            // --- 6. Thread-based (Класичні потоки Thread) ---
            sw.Restart();
            var threadBag = new ConcurrentBag<Guest>();
            var threads = new List<Thread>();
            int threadCount = 4; 
            int tBatchSize = allGuests.Count / threadCount;

            for (int i = 0; i < threadCount; i++)
            {
                int start = i * tBatchSize;
                int end = (i == threadCount - 1) ? allGuests.Count : start + tBatchSize;

                var t = new Thread(() =>
                {
                    for (int j = start; j < end; j++)
                    {
                        var guest = allGuests[j];
                        if (guest.Name.Contains("a") && guest.Phone.Contains("1"))
                            threadBag.Add(guest);
                    }
                });
                t.Start();
                threads.Add(t);
            }
            foreach (var t in threads) t.Join(); 
            sw.Stop();
            results.Add(new TestResultViewModel { Method = $"6. Thread-based ({threadCount} threads)", Time = sw.ElapsedTicks, FoundCount = threadBag.Count });

            // --- 7. ThreadPool (Пул потоків) ---
            sw.Restart();
            var poolBag = new ConcurrentBag<Guest>();
            int poolChunks = 8; 
            int pBatchSize = allGuests.Count / poolChunks;
            using (var countdown = new CountdownEvent(poolChunks)) 
            {
                for (int i = 0; i < poolChunks; i++)
                {
                    int start = i * pBatchSize;
                    int end = (i == poolChunks - 1) ? allGuests.Count : start + pBatchSize;

                    ThreadPool.QueueUserWorkItem(_ =>
                    {
                        try
                        {
                            for (int j = start; j < end; j++)
                            {
                                var guest = allGuests[j];
                                if (guest.Name.Contains("a") && guest.Phone.Contains("1"))
                                    poolBag.Add(guest);
                            }
                        }
                        finally
                        {
                            countdown.Signal(); 
                        }
                    });
                }
                countdown.Wait(); 
            }
            sw.Stop();
            results.Add(new TestResultViewModel { Method = "7. ThreadPool (QueueUserWorkItem)", Time = sw.ElapsedTicks, FoundCount = poolBag.Count });


            ViewBag.Results = results;
           
            ViewBag.GuestCount = allGuests.Count;
            return View("Index");
        }
    }

    public class TestResultViewModel
    {
        public string Method { get; set; }
        public long Time { get; set; } 
        public int FoundCount { get; set; }
        public double TimeMs => TimeSpan.FromTicks(Time).TotalMilliseconds;
    }
}

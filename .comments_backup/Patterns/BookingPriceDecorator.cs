namespace HotelBooking_2.Patterns
{
    public interface IBookingPrice
    {
        double GetPrice();
        string GetDescription();
    }

    // 2. Базовий компонент (ціна самої кімнати)
    public class BaseRoomPrice : IBookingPrice
    {
        private readonly double _pricePerNight;
        private readonly int _days;

        public BaseRoomPrice(double pricePerNight, int days)
        {
            _pricePerNight = pricePerNight;
            _days = days;
        }

        public double GetPrice() => _pricePerNight * _days;

        public string GetDescription() => $"Базова вартість кімнати за {_days} ночей";
    }

    // 3. Базовий клас Декоратора
    public abstract class BookingPriceDecorator : IBookingPrice
    {
        protected readonly IBookingPrice _bookingPrice;

        public BookingPriceDecorator(IBookingPrice bookingPrice)
        {
            _bookingPrice = bookingPrice;
        }

        public virtual double GetPrice() => _bookingPrice.GetPrice();

        public virtual string GetDescription() => _bookingPrice.GetDescription();
    }

    // 4. Конкретний декоратор: Сніданок (ціна залежить від кількості днів)
    public class BreakfastDecorator : BookingPriceDecorator
    {
        private readonly int _days;
        private readonly double _breakfastPricePerDay = 15.0; // 15$ за день

        public BreakfastDecorator(IBookingPrice bookingPrice, int days) : base(bookingPrice)
        {
            _days = days;
        }

        public override double GetPrice() => base.GetPrice() + (_breakfastPricePerDay * _days);

        public override string GetDescription() => base.GetDescription() + ", Сніданок включено";
    }

    // 5. Конкретний декоратор: Трансфер (фіксована ціна)
    public class TransferDecorator : BookingPriceDecorator
    {
        private readonly double _transferPrice = 50.0; // Одноразово 50$

        public TransferDecorator(IBookingPrice bookingPrice) : base(bookingPrice) { }

        public override double GetPrice() => base.GetPrice() + _transferPrice;

        public override string GetDescription() => base.GetDescription() + ", Трансфер з аеропорту";
    }

    //public class SpaDecorator : BookingPriceDecorator
    //{
    //    private readonly double _spaPrice = 100.0; 

    //    public SpaDecorator(IBookingPrice bookingPrice) : base(bookingPrice) { }

    //    public override double GetPrice() => base.GetPrice() + _spaPrice;

    //    public override string GetDescription() => base.GetDescription() + ", Спа";
    //}
}

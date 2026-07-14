# Создаёт резервную копию и нормализует большие пробелы в текстовых файлах
$root = Get-Location
$backupDir = Join-Path $root ".whitespace_backup"
if (-not (Test-Path $backupDir)) { New-Item -ItemType Directory -Path $backupDir | Out-Null }

$extensions = @('*.cs','*.cshtml','*.html','*.js','*.css','*.json','*.xml','*.csproj','*.txt','*.razor','*.md')

Get-ChildItem -Path $root -Recurse -File | Where-Object { $extensions -contains $_.Extension -or $extensions -contains "*$_" } | ForEach-Object {
	$file = $_.FullName
	# skip backup dir
	if ($file -like "*$backupDir*") { return }
	$rel = $file.Substring($root.Path.Length).TrimStart('\')
	$backupPath = Join-Path $backupDir $rel
	$backupFolder = Split-Path $backupPath -Parent
	if (-not (Test-Path $backupFolder)) { New-Item -ItemType Directory -Path $backupFolder | Out-Null }
	Copy-Item -Path $file -Destination $backupPath -Force

	$content = Get-Content -Raw -LiteralPath $file -ErrorAction Stop

	# Нормализация:
	# 1) Удалить пробелы в конце строк
	# 2) Удалить строки, состоящие только из пробелов (сделать их пустыми)
	# 3) Ограничить последовательные пустые строки до одной
	# 4) Сократить очень длинные последовательности пробелов внутри строки (>=8) до одного пробела, сохраняя начальную индентацию

	$lines = $content -split "\r?\n"
	$newLines = @()
	foreach ($line in $lines) {
		# убрать пробелы в конце
		$trimEnd = $line.TrimEnd()
		# если строка состоит только из пробелов, сделать пустой
		if ($trimEnd -match '^[\s]*$') {
			$trimEnd = ''
		}
		else {
			# выделить начальную индентацию
			if ($trimEnd -match '^(\s*)(.*)$') {
				$indent = $matches[1]
				$rest = $matches[2]
				# заменить длинные группы пробелов (8 и более) на один пробел
				$rest = [regex]::Replace($rest, ' {8,}', ' ')
				$trimEnd = $indent + $rest
			}
		}
		$newLines += $trimEnd
	}

	# сократить последовательные пустые строки до одной
	$collapsed = @()
	$prevEmpty = $false
	foreach ($ln in $newLines) {
		if ($ln -eq '') {
			if (-not $prevEmpty) { $collapsed += $ln; $prevEmpty = $true } else { }
		} else { $collapsed += $ln; $prevEmpty = $false }
	}

	$newContent = ($collapsed -join [Environment]::NewLine)

	Set-Content -LiteralPath $file -Value $newContent -Encoding UTF8
}

Write-Host "Whitespace normalization completed. Backups are in: $backupDir"
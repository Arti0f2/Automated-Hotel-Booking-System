# Backup and remove non-documentation comments in .cs files
$root = Get-Location
$backupDir = Join-Path $root ".comments_backup"
if (-not (Test-Path $backupDir)) { New-Item -ItemType Directory -Path $backupDir | Out-Null }

Get-ChildItem -Path $root -Recurse -Include *.cs | ForEach-Object {
	$file = $_.FullName
	$rel = $file.Substring($root.Path.Length).TrimStart('\')
	$backupPath = Join-Path $backupDir $rel
	$backupFolder = Split-Path $backupPath -Parent
	if (-not (Test-Path $backupFolder)) { New-Item -ItemType Directory -Path $backupFolder | Out-Null }
	Copy-Item -Path $file -Destination $backupPath -Force

	$content = Get-Content -Raw -LiteralPath $file

	# Remove block comments /* ... */
	$content = [regex]::Replace($content, '/\*[\s\S]*?\*/', '', [System.Text.RegularExpressions.RegexOptions]::Multiline)

	# Remove single-line comments that are NOT XML doc comments (i.e., lines not starting with optional whitespace then '///')
	$content = [regex]::Replace($content, '^[ \t]*//(?!/).*$', '', [System.Text.RegularExpressions.RegexOptions]::Multiline)

	# Trim trailing whitespace on lines created by removals
	$lines = $content -split "\r?\n"
	$newLines = $lines | ForEach-Object { $_.TrimEnd() }
	$newContent = ($newLines -join [Environment]::NewLine)

	Set-Content -LiteralPath $file -Value $newContent -Encoding UTF8
}

Write-Host "Comments removal completed. Backups are in: $backupDir"
$files = @('tools/find_comment_candidates.ps1','tools/find_identifier_candidates.ps1')
foreach($f in $files){
	if(Test-Path $f){
		try{ Remove-Item -LiteralPath $f -Force -ErrorAction Stop; Write-Output "Removed: $f" }
		catch{ Write-Output "Failed remove: $f - $($_.Exception.Message)" }
	} else { Write-Output "Not found: $f" }
}

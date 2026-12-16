# Chạy trên Windows đã cài .NET 8 SDK. Lưu kết quả thật, dừng nếu lỗi.
$ErrorActionPreference = 'Stop'
Set-Location (Split-Path $PSScriptRoot -Parent)
$env:DOTNET_CLI_TELEMETRY_OPTOUT = '1'
$stamp = Get-Date -Format 'yyyyMMdd_HHmmss'
$out = Join-Path 'Results' $stamp
New-Item -ItemType Directory -Path $out -Force | Out-Null
function Check { if ($LASTEXITCODE -ne 0) { throw "dotnet thất bại, exit code $LASTEXITCODE" } }
dotnet --info | Out-File (Join-Path $out 'dotnet-info.txt') -Encoding utf8
Check
dotnet restore CuuHo.sln
Check
dotnet build CuuHo.sln -c Release --no-restore
Check
dotnet test CuuHo.Tests/CuuHo.Tests.csproj -c Release --no-build --logger 'trx;LogFileName=cuuho.trx' --results-directory (Join-Path (Get-Location) $out)
Check
$demo = 'Tools/CuuHo.Demo/CuuHo.Demo.csproj'
dotnet build $demo -c Release
Check
foreach ($mode in @('demo','ai','ai-expanded','structures','benchmark','multistop')) {
    $name = if ($mode -eq 'demo') { 'demo.txt' } else { "$mode.csv" }
    dotnet run --project $demo -c Release --no-build -- $mode | Out-File (Join-Path $out $name) -Encoding utf8
    Check
}
dotnet run --project $demo -c Release --no-build -- experiment 500 10 3000 | Out-File (Join-Path $out 'experiment.csv') -Encoding utf8
Check
Write-Host "Kết quả thực đã ghi tại $out. Kiểm tra TRX và các CSV trước khi sử dụng."

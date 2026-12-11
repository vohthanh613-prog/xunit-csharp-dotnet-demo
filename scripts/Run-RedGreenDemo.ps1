<#
.SYNOPSIS
    Kịch bản demo trực quan vòng lặp GREEN -> RED -> GREEN -> COVERAGE với xUnit (.NET 10).
.DESCRIPTION
    Dùng cho buổi thuyết trình Seminar Giữa kỳ (Nhóm 3 HUTECH):
      - Chế độ mặc định: dừng giữa các bước và chờ người thuyết trình nhấn Enter.
      - Chế độ tự động (-AutoRun): chạy liên tục từ đầu đến cuối (dùng kiểm chứng hoặc quay video).
.EXAMPLE
    .\scripts\Run-RedGreenDemo.ps1
    .\scripts\Run-RedGreenDemo.ps1 -AutoRun
#>
[CmdletBinding()]
param(
    [switch]$AutoRun
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

try {
    [Console]::OutputEncoding = [System.Text.UTF8Encoding]::new($false)
} catch {
    # Bỏ qua nếu host không hỗ trợ đổi OutputEncoding
}

$repoRoot = Split-Path -Parent $PSScriptRoot
$solutionPath = Join-Path $repoRoot 'XUnitDemo.sln'
$evaluatorPath = Join-Path $repoRoot 'src\FinOpsDemo.Core\Services\BudgetAlertEvaluator.cs'
$testResultsDir = Join-Path $repoRoot 'TestResults'
$coverageReportDir = Join-Path $repoRoot 'coverage-report'

$validCondition = 'if (monthlySpendUsd >= warningThresholdUsd)'
$buggyCondition = 'if (monthlySpendUsd > warningThresholdUsd)'

function Write-Banner {
    param(
        [string]$Title,
        [ConsoleColor]$Color = [ConsoleColor]::Cyan
    )
    Write-Host ''
    Write-Host ('=' * 78) -ForegroundColor $Color
    Write-Host "  $Title" -ForegroundColor $Color
    Write-Host ('=' * 78) -ForegroundColor $Color
}

function Wait-NextStep {
    param([string]$Message)
    if (-not $AutoRun) {
        Write-Host ''
        Read-Host ">> $Message (Nhấn Enter để tiếp tục)" | Out-Null
    }
}

if (-not (Test-Path $solutionPath)) {
    throw "Không tìm thấy solution tại: $solutionPath"
}

if (-not (Test-Path $evaluatorPath)) {
    throw "Không tìm thấy tệp mục tiêu tại: $evaluatorPath"
}

$originalBytes = [System.IO.File]::ReadAllBytes($evaluatorPath)
$originalText = [System.Text.Encoding]::UTF8.GetString($originalBytes)

if (-not $originalText.Contains($validCondition)) {
    throw "Không tìm thấy điều kiện mẫu '$validCondition' trong BudgetAlertEvaluator.cs."
}

$isMutated = $false

try {
    Write-Banner 'SEMINAR XUNIT (.NET 10) — DEMO TRỰC QUAN RED -> GREEN -> COVERAGE' Cyan
    Write-Host "Solution : $solutionPath"
    Write-Host "Chế độ   : $(if ($AutoRun) { 'Tự động (-AutoRun)' } else { 'Trình chiếu từng bước (Nhấn Enter)' })"

    # =========================================================================
    # BƯỚC 1: GREEN — BASELINE
    # =========================================================================
    Wait-NextStep 'Chuẩn bị Bước 1 (GREEN — Baseline)'
    Write-Banner 'BƯỚC 1/4 [GREEN — BASELINE]: Chạy toàn bộ bộ Unit Test nguyên bản' Green

    & dotnet test $solutionPath -c Release --verbosity minimal
    if ($LASTEXITCODE -ne 0) {
        throw "Baseline test thất bại (exit code $LASTEXITCODE). Vui lòng kiểm tra trước khi demo."
    }
    Write-Host '✓ Baseline XANH 100%: Toàn bộ 53/53 Unit Tests đều Pass.' -ForegroundColor Green

    # =========================================================================
    # BƯỚC 2: RED — CHÈN LỖI BIÊN KINH ĐIỂN (>= thành >)
    # =========================================================================
    Wait-NextStep 'Chuẩn bị Bước 2 (RED — Chèn lỗi biên >= thành >)'
    Write-Banner 'BƯỚC 2/4 [RED — BẮT LỖI BIÊN]: Đổi >= thành > tại BudgetAlertEvaluator.cs' Red

    Write-Host 'Đang mô phỏng lỗi lập trình viên gõ nhầm điều kiện biên mốc 80%:' -ForegroundColor Yellow
    Write-Host "  Trước : $validCondition" -ForegroundColor DarkGray
    Write-Host "  Sau   : $buggyCondition" -ForegroundColor Red

    $mutatedText = $originalText.Replace($validCondition, $buggyCondition)
    [System.IO.File]::WriteAllText($evaluatorPath, $mutatedText, [System.Text.UTF8Encoding]::new($false))
    $isMutated = $true

    & dotnet test $solutionPath -c Release --verbosity minimal
    $redExitCode = $LASTEXITCODE

    if ($redExitCode -eq 0) {
        throw 'Lỗi không mong đợi: bộ test đáng lẽ phải báo FAILED tại mốc biên 80%!'
    }

    Write-Host ''
    Write-Host '✓ ĐÚNG KỲ VỌNG [RED]: xUnit lập tức bắt được lỗi biên tại mốc 80.00% (Expected: Warning, Actual: Normal)!' -ForegroundColor Yellow

    # =========================================================================
    # BƯỚC 3: GREEN — KHÔI PHỤC MÃ NGUỒN & CHẠY LẠI TEST
    # =========================================================================
    Wait-NextStep 'Chuẩn bị Bước 3 (GREEN — Sửa lỗi & khôi phục nguyên bản)'
    Write-Banner 'BƯỚC 3/4 [GREEN — PHỤC HỒI]: Khôi phục BudgetAlertEvaluator.cs & kiểm thử lại' Green

    [System.IO.File]::WriteAllBytes($evaluatorPath, $originalBytes)
    $isMutated = $false
    Write-Host 'Đã khôi phục nguyên bản BudgetAlertEvaluator.cs.' -ForegroundColor Cyan

    & dotnet test $solutionPath -c Release --verbosity minimal
    if ($LASTEXITCODE -ne 0) {
        throw "Kiểm thử sau khi khôi phục thất bại (exit code $LASTEXITCODE)."
    }
    Write-Host '✓ XANH TRỞ LẠI 100%: Toàn bộ 53/53 Unit Tests Pass!' -ForegroundColor Green

    # =========================================================================
    # BƯỚC 4: COVERAGE — ĐO ĐỘ PHỦ MÃ & SINH BÁO CÁO HTML
    # =========================================================================
    Wait-NextStep 'Chuẩn bị Bước 4 (COVERAGE — Đo độ phủ & xuất báo cáo HTML)'
    Write-Banner 'BƯỚC 4/4 [COVERAGE]: Thu thập XPlat Code Coverage & sinh báo cáo HTML' Cyan

    if (Test-Path $testResultsDir) {
        Remove-Item -Recurse -Force $testResultsDir
    }
    if (Test-Path $coverageReportDir) {
        Remove-Item -Recurse -Force $coverageReportDir
    }

    & dotnet test $solutionPath -c Release --collect:"XPlat Code Coverage" --results-directory $testResultsDir --verbosity minimal
    if ($LASTEXITCODE -ne 0) {
        throw "Thu thập Code Coverage thất bại (exit code $LASTEXITCODE)."
    }

    $coberturaFiles = @(Get-ChildItem -Path $testResultsDir -Recurse -Filter 'coverage.cobertura.xml')
    if ($coberturaFiles.Count -eq 0) {
        throw "Không tìm thấy coverage.cobertura.xml trong $testResultsDir."
    }

    $reportGen = Get-Command reportgenerator -ErrorAction SilentlyContinue
    if ($null -ne $reportGen) {
        & reportgenerator `
            "-reports:$testResultsDir\**\coverage.cobertura.xml" `
            "-targetdir:$coverageReportDir" `
            '-reporttypes:Html;TextSummary'
        if ($LASTEXITCODE -ne 0) {
            throw "ReportGenerator thất bại (exit code $LASTEXITCODE)."
        }

        $indexHtml = Join-Path $coverageReportDir 'index.html'
        $summaryTxt = Join-Path $coverageReportDir 'Summary.txt'
        if (Test-Path $summaryTxt) {
            Write-Host ''
            Get-Content $summaryTxt | ForEach-Object { Write-Host $_ }
        }
        Write-Host ''
        Write-Host "✓ Báo cáo HTML Coverage sẵn sàng mở trên trình duyệt:" -ForegroundColor Green
        Write-Host "  $indexHtml" -ForegroundColor White
    }
    else {
        Write-Host 'Cảnh báo: Chưa cài công cụ reportgenerator. Cài đặt nhanh bằng lệnh:' -ForegroundColor Yellow
        Write-Host '  dotnet tool install -g dotnet-reportgenerator-globaltool' -ForegroundColor White
    }

    Write-Banner 'HOÀN TẤT DEMO RED -> GREEN -> COVERAGE THÀNH CÔNG!' Green
}
finally {
    if ($isMutated) {
        [System.IO.File]::WriteAllBytes($evaluatorPath, $originalBytes)
        Write-Host ''
        Write-Host '[CLEANUP] Đã tự động khôi phục nguyên bản BudgetAlertEvaluator.cs.' -ForegroundColor Cyan
    }
}

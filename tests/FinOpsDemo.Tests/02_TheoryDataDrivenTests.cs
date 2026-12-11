using System.Collections;
using System.Globalization;
using AwesomeAssertions;
using FinOpsDemo.Core.Models;
using FinOpsDemo.Core.Services;
using Xunit;

namespace FinOpsDemo.Tests;

/// <summary>
/// Bài 2: Minh họa đầy đủ 3 kỹ thuật Data-Driven Testing của xUnit:
/// [InlineData], [MemberData] và [ClassData].
/// </summary>
public sealed class TheoryDataDrivenTests
{
    private readonly BudgetAlertEvaluator _alertEvaluator = new();
    private readonly PasswordPolicyValidator _passwordValidator = new();
    private readonly CostCalculator _costCalculator = new();

    // =========================================================================
    // 1. [InlineData] — Kiểm thử giá trị biên (Boundary Value Analysis)
    // =========================================================================

    [Theory]
    [InlineData("0.00", "100.00", 80, BudgetStatus.Normal)]
    [InlineData("79.99", "100.00", 80, BudgetStatus.Normal)]
    [InlineData("80.00", "100.00", 80, BudgetStatus.Warning)]
    [InlineData("99.99", "100.00", 80, BudgetStatus.Warning)]
    [InlineData("100.00", "100.00", 80, BudgetStatus.Exceeded)]
    [InlineData("125.00", "100.00", 80, BudgetStatus.Exceeded)]
    public void Evaluate_SpendBoundaryPercentages_ReturnsExpectedBudgetStatus(
        string monthlySpendText,
        string budgetCapText,
        int warningThresholdPct,
        BudgetStatus expectedStatus)
    {
        // Arrange
        decimal monthlySpendUsd = decimal.Parse(monthlySpendText, CultureInfo.InvariantCulture);
        decimal budgetCapUsd = decimal.Parse(budgetCapText, CultureInfo.InvariantCulture);

        // Act
        BudgetStatus actualStatus = _alertEvaluator.Evaluate(monthlySpendUsd, budgetCapUsd, warningThresholdPct);

        // Assert
        actualStatus.Should().Be(expectedStatus);
    }

    [Theory]
    [InlineData("-0.01", "100.00", 80, "monthlySpendUsd")]
    [InlineData("10.00", "0.00", 80, "budgetCapUsd")]
    [InlineData("10.00", "-50.00", 80, "budgetCapUsd")]
    [InlineData("10.00", "100.00", 0, "warningThresholdPct")]
    [InlineData("10.00", "100.00", 101, "warningThresholdPct")]
    public void Evaluate_OutOfRangeArguments_ThrowsArgumentOutOfRangeException(
        string monthlySpendText,
        string budgetCapText,
        int warningThresholdPct,
        string expectedParamName)
    {
        // Arrange
        decimal monthlySpendUsd = decimal.Parse(monthlySpendText, CultureInfo.InvariantCulture);
        decimal budgetCapUsd = decimal.Parse(budgetCapText, CultureInfo.InvariantCulture);

        // Act
        Action act = () => _alertEvaluator.Evaluate(monthlySpendUsd, budgetCapUsd, warningThresholdPct);

        // Assert
        act.Should()
            .Throw<ArgumentOutOfRangeException>()
            .WithParameterName(expectedParamName);
    }

    [Theory]
    [InlineData(null, PasswordStrength.Weak, false)]
    [InlineData("", PasswordStrength.Weak, false)]
    [InlineData("Ab1!xyz", PasswordStrength.Weak, false)]
    [InlineData(" Abcd1234", PasswordStrength.Weak, false)]
    [InlineData("Abcd1234 ", PasswordStrength.Weak, false)]
    [InlineData("Abcd1234\0", PasswordStrength.Weak, false)]
    [InlineData("abcdefgh1", PasswordStrength.Weak, false)]
    [InlineData("ABCDEFGH1", PasswordStrength.Weak, false)]
    [InlineData("Abcdefgh", PasswordStrength.Weak, false)]
    [InlineData("Abcd1234", PasswordStrength.Medium, true)]
    [InlineData("Abcd1234!", PasswordStrength.Medium, true)]
    [InlineData("Abcdefgh1234", PasswordStrength.Medium, true)]
    [InlineData("Abcd1234!@#9", PasswordStrength.Strong, true)]
    [InlineData("Hutech@2026!Win", PasswordStrength.Strong, true)]
    public void EvaluateStrength_PasswordPolicyCases_ReturnsExpectedStrengthAndAcceptability(
        string? password,
        PasswordStrength expectedStrength,
        bool expectedAcceptable)
    {
        // Arrange — dữ liệu được truyền tự động qua [InlineData]

        // Act
        PasswordStrength actualStrength = _passwordValidator.EvaluateStrength(password);
        bool actualAcceptable = _passwordValidator.IsAcceptable(password);

        // Assert
        actualStrength.Should().Be(expectedStrength);
        actualAcceptable.Should().Be(expectedAcceptable);
    }

    // =========================================================================
    // 2. [MemberData] — Ma trận ngưỡng MinCacheTokens (-1, ==, +1) theo nhiều model
    // =========================================================================

    public static IEnumerable<object[]> CacheThresholdMatrixData()
    {
        // Claude Sonnet 4: Input $3/M, Write 1.25x, Read 0.10x, MinCacheTokens = 1024
        yield return ["claude-below-min (-1)", 3.00m, 15.00m, 1.25m, 0.10m, 1024, 0, 1023, 0.003069m];
        yield return ["claude-exact-min (==)", 3.00m, 15.00m, 1.25m, 0.10m, 1024, 0, 1024, 0.000307m];
        yield return ["claude-above-min (+1)", 3.00m, 15.00m, 1.25m, 0.10m, 1024, 0, 1025, 0.000308m];

        // Gemini 2.5 Pro: Input $1.25/M, Write 1.00x, Read 0.25x, MinCacheTokens = 2048
        yield return ["gemini-below-min (-1)", 1.25m, 10.00m, 1.00m, 0.25m, 2048, 1000, 1047, 0.002559m];
        yield return ["gemini-exact-min (==)", 1.25m, 10.00m, 1.00m, 0.25m, 2048, 1000, 1048, 0.001578m];
        yield return ["gemini-above-min (+1)", 1.25m, 10.00m, 1.00m, 0.25m, 2048, 1001, 1048, 0.001579m];
    }

    [Theory]
    [MemberData(nameof(CacheThresholdMatrixData))]
    public void CalculateTurnCost_CacheThresholdBoundaries_AppliesStandardOrCachedRate(
        string scenarioId,
        decimal inputPricePerMillion,
        decimal outputPricePerMillion,
        decimal cacheWriteMultiplier,
        decimal cacheReadMultiplier,
        int minCacheTokens,
        int cacheWriteTokens,
        int cacheReadTokens,
        decimal expectedUsd)
    {
        // Arrange
        var model = new PricingModel(
            ModelId: scenarioId,
            InputPricePerMillionUsd: inputPricePerMillion,
            OutputPricePerMillionUsd: outputPricePerMillion,
            CacheWriteMultiplier: cacheWriteMultiplier,
            CacheReadMultiplier: cacheReadMultiplier,
            MinCacheTokens: minCacheTokens);

        // Act
        decimal actualUsd = _costCalculator.CalculateTurnCost(
            model,
            uncachedInputTokens: 0,
            cacheWriteTokens: cacheWriteTokens,
            cacheReadTokens: cacheReadTokens,
            outputTokens: 0);

        // Assert
        actualUsd.Should().Be(expectedUsd, because: $"kịch bản '{scenarioId}' phải tính đúng ngưỡng MinCacheTokens");
    }

    // =========================================================================
    // 3. [ClassData] — Tách bộ dữ liệu kiểm thử ra lớp riêng biệt, dễ tái sử dụng
    // =========================================================================

    [Theory]
    [ClassData(typeof(CostScenarioTestData))]
    public void CalculateTurnCost_MultiModelScenariosFromClassData_ReturnsExpectedUsd(
        string scenarioName,
        decimal inputPricePerMillion,
        decimal outputPricePerMillion,
        decimal cacheWriteMultiplier,
        decimal cacheReadMultiplier,
        int minCacheTokens,
        int uncachedInputTokens,
        int cacheWriteTokens,
        int cacheReadTokens,
        int outputTokens,
        decimal expectedUsd)
    {
        // Arrange
        var model = new PricingModel(
            ModelId: scenarioName,
            InputPricePerMillionUsd: inputPricePerMillion,
            OutputPricePerMillionUsd: outputPricePerMillion,
            CacheWriteMultiplier: cacheWriteMultiplier,
            CacheReadMultiplier: cacheReadMultiplier,
            MinCacheTokens: minCacheTokens);

        // Act
        decimal actualUsd = _costCalculator.CalculateTurnCost(
            model,
            uncachedInputTokens,
            cacheWriteTokens,
            cacheReadTokens,
            outputTokens);

        // Assert
        actualUsd.Should().Be(expectedUsd, because: $"kịch bản '{scenarioName}' phải khớp bảng giá thực tế");
    }
}

/// <summary>
/// Lớp dữ liệu độc lập phục vụ thuộc tính [ClassData] của xUnit.
/// </summary>
public sealed class CostScenarioTestData : IEnumerable<object[]>
{
    public IEnumerator<object[]> GetEnumerator()
    {
        // GPT-4.1: hỏi đáp ngắn không dùng cache -> $0.004 + $0.004 = $0.008
        yield return ["gpt-4.1-short-qa", 2.00m, 8.00m, 1.00m, 0.25m, 1024, 2_000, 0, 0, 500, 0.008m];

        // Claude Sonnet 4: đọc cache ấm (50K cache read) -> $0.003 + $0.015 + $0.015 = $0.033
        yield return ["claude-sonnet-warm-cache", 3.00m, 15.00m, 1.25m, 0.10m, 1024, 1_000, 0, 50_000, 1_000, 0.033m];

        // Claude Sonnet 4: ghi cache lần đầu (20K cache write) -> $0.003 + $0.075 + $0.015 = $0.093
        yield return ["claude-sonnet-cache-write", 3.00m, 15.00m, 1.25m, 0.10m, 1024, 1_000, 20_000, 0, 1_000, 0.093m];

        // Gemini 2.5 Flash: xử lý lô lớn giá tiết kiệm -> $0.030 + $0.030 + $0.025 = $0.085
        yield return ["gemini-2.5-flash-batch", 0.30m, 2.50m, 1.00m, 0.25m, 1024, 100_000, 0, 400_000, 10_000, 0.085m];
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

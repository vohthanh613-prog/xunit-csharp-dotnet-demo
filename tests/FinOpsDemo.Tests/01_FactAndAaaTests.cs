using AwesomeAssertions;
using FinOpsDemo.Core.Models;
using FinOpsDemo.Core.Services;
using Xunit;

namespace FinOpsDemo.Tests;

/// <summary>
/// Bài 1: Minh họa [Fact], cấu trúc chuẩn AAA (Arrange - Act - Assert),
/// độ chính xác của kiểu decimal trong tài chính và kiểm thử ngoại lệ (Exception).
/// </summary>
public sealed class FactAndAaaTests
{
    private static readonly PricingModel ClaudeSonnet = new(
        ModelId: "claude-sonnet-4",
        InputPricePerMillionUsd: 3.00m,
        OutputPricePerMillionUsd: 15.00m,
        CacheWriteMultiplier: 1.25m,
        CacheReadMultiplier: 0.10m,
        MinCacheTokens: 1024);

    [Fact]
    public void CalculateTurnCost_StandardTokensWithoutCache_ReturnsExactDecimalCost()
    {
        // Arrange
        var calculator = new CostCalculator();

        // Act
        decimal actualCost = calculator.CalculateTurnCost(
            ClaudeSonnet,
            uncachedInputTokens: 10_000,
            cacheWriteTokens: 0,
            cacheReadTokens: 0,
            outputTokens: 2_000);

        // Assert
        // 10,000 * $3/1M = $0.03; 2,000 * $15/1M = $0.03 => tổng = $0.06
        Assert.Equal(0.06m, actualCost);
    }

    [Fact]
    public void CalculateTurnCost_SummingFractionalTurns_AvoidsFloatingPointDrift()
    {
        // Arrange
        var calculator = new CostCalculator();
        var unitModel = new PricingModel("unit-rate", InputPricePerMillionUsd: 1.00m, OutputPricePerMillionUsd: 1.00m);

        // Act
        // Nếu dùng double: 0.1d + 0.2d = 0.30000000000000004 (sai số dấu phẩy động IEEE-754)
        decimal turn1 = calculator.CalculateTurnCost(unitModel, 100_000, 0, 0, 0);
        decimal turn2 = calculator.CalculateTurnCost(unitModel, 200_000, 0, 0, 0);
        decimal total = turn1 + turn2;

        // Assert
        turn1.Should().Be(0.1m);
        turn2.Should().Be(0.2m);
        total.Should().Be(0.3m);
    }

    [Fact]
    public void CalculateTurnCost_MidpointAtSeventhDecimal_RoundsAwayFromZeroToSixDecimals()
    {
        // Arrange
        var calculator = new CostCalculator();
        var microModel = new PricingModel("micro-rate", InputPricePerMillionUsd: 0.10m, OutputPricePerMillionUsd: 0.10m);

        // Act
        // 25 * $0.10 / 1,000,000 = 0.0000025 => AwayFromZero làm tròn thành 0.000003 (khác ToEven = 0.000002)
        decimal actualCost = calculator.CalculateTurnCost(microModel, 25, 0, 0, 0);

        // Assert
        actualCost.Should().Be(0.000003m);
    }

    [Fact]
    public void CalculateTurnCost_AllZeroTokens_ReturnsZero()
    {
        // Arrange
        var calculator = new CostCalculator();

        // Act
        decimal actualCost = calculator.CalculateTurnCost(ClaudeSonnet, 0, 0, 0, 0);

        // Assert
        actualCost.Should().Be(0m);
    }

    [Fact]
    public void CalculateTurnCost_NullPricingModel_ThrowsArgumentNullException()
    {
        // Arrange
        var calculator = new CostCalculator();

        // Act
        Action act = () => calculator.CalculateTurnCost(null!, 1_000, 0, 0, 500);

        // Assert
        act.Should()
            .Throw<ArgumentNullException>()
            .WithParameterName("model");
    }

    [Fact]
    public void CalculateTurnCost_NegativeInputTokens_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        var calculator = new CostCalculator();

        // Act
        ArgumentOutOfRangeException ex = Assert.Throws<ArgumentOutOfRangeException>(
            () => calculator.CalculateTurnCost(ClaudeSonnet, -1, 0, 0, 100));

        // Assert
        Assert.Equal("uncachedInputTokens", ex.ParamName);
    }

    [Fact]
    public void CalculateTurnCost_NegativeCacheWriteTokens_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        var calculator = new CostCalculator();

        // Act
        Action act = () => calculator.CalculateTurnCost(ClaudeSonnet, 100, -5, 0, 100);

        // Assert
        act.Should()
            .Throw<ArgumentOutOfRangeException>()
            .WithParameterName("cacheWriteTokens");
    }

    [Fact]
    public void CalculateTurnCost_NegativeOutputTokens_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        var calculator = new CostCalculator();

        // Act
        ArgumentOutOfRangeException ex = Assert.Throws<ArgumentOutOfRangeException>(
            () => calculator.CalculateTurnCost(ClaudeSonnet, 100, 0, 0, -10));

        // Assert
        Assert.Equal("outputTokens", ex.ParamName);
    }
}

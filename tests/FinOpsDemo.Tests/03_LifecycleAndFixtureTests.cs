using AwesomeAssertions;
using FinOpsDemo.Core.Models;
using FinOpsDemo.Core.Services;
using Xunit;

namespace FinOpsDemo.Tests;

/// <summary>
/// Fixture dùng chung giữa tất cả các test trong cùng một class qua IClassFixture.
/// Chỉ khởi tạo đúng 1 lần trước test đầu tiên và Dispose 1 lần sau test cuối cùng.
/// </summary>
public sealed class PricingCatalogFixture : IDisposable
{
    public Guid FixtureId { get; } = Guid.NewGuid();
    public int LoadCount { get; }
    public bool IsDisposed { get; private set; }
    public IReadOnlyDictionary<string, PricingModel> Catalog { get; }

    public PricingCatalogFixture()
    {
        // Giả lập nạp danh mục bảng giá tốn tài nguyên (đọc file cấu hình / khởi tạo cache)
        Catalog = new Dictionary<string, PricingModel>(StringComparer.OrdinalIgnoreCase)
        {
            ["gpt-4.1"] = new("gpt-4.1", 2.00m, 8.00m, 1.00m, 0.25m, 1024),
            ["claude-sonnet-4"] = new("claude-sonnet-4", 3.00m, 15.00m, 1.25m, 0.10m, 1024),
            ["gemini-2.5-pro"] = new("gemini-2.5-pro", 1.25m, 10.00m, 1.00m, 0.25m, 2048),
            ["gemini-2.5-flash"] = new("gemini-2.5-flash", 0.30m, 2.50m, 1.00m, 0.25m, 1024)
        };

        LoadCount = 1;
    }

    public PricingModel GetRequiredModel(string modelId)
        => Catalog.TryGetValue(modelId, out PricingModel? model)
            ? model
            : throw new KeyNotFoundException($"Model '{modelId}' does not exist in PricingCatalogFixture.");

    public void Dispose()
    {
        IsDisposed = true;
    }
}

/// <summary>
/// Bài 3: Minh họa vòng đời đặc trưng của xUnit:
/// - Mỗi test method chạy trên 1 instance class mới hoàn toàn (Constructor -> Test -> Dispose).
/// - Dữ liệu nặng dùng chung được tách vào IClassFixture&lt;PricingCatalogFixture&gt;.
/// </summary>
public sealed class LifecycleAndFixtureTests : IClassFixture<PricingCatalogFixture>, IDisposable
{
    private readonly PricingCatalogFixture _fixture;
    private readonly CostCalculator _calculator;
    private readonly List<string> _perTestAuditLog;
    private int _perTestCounter;

    // Chạy MỚI trước từng test method (tương đương [SetUp] ở NUnit)
    public LifecycleAndFixtureTests(PricingCatalogFixture fixture)
    {
        _fixture = fixture;
        _calculator = new CostCalculator();
        _perTestAuditLog = ["constructor-setup"];
        _perTestCounter = 0;
    }

    // Chạy sau từng test method (tương đương [TearDown] ở NUnit)
    public void Dispose()
    {
        _perTestAuditLog.Clear();
    }

    [Fact]
    public void InstanceIsolation_FirstTestMutatesState_StartsFromFreshConstructorValues()
    {
        // Arrange
        int initialCounter = _perTestCounter;

        // Act
        _perTestCounter += 1;
        _perTestAuditLog.Add("mutated-in-first-test");

        // Assert
        initialCounter.Should().Be(0);
        _perTestCounter.Should().Be(1);
        _perTestAuditLog.Should().HaveCount(2);
    }

    [Fact]
    public void InstanceIsolation_SecondTestMutatesState_DoesNotLeakStateFromOtherTests()
    {
        // Arrange
        // Dù test khác đã tăng _perTestCounter, xUnit tạo instance mới nên giá trị luôn reset về 0
        int initialCounter = _perTestCounter;

        // Act
        _perTestCounter += 99;
        _perTestAuditLog.Add("mutated-in-second-test");

        // Assert
        initialCounter.Should().Be(0);
        _perTestCounter.Should().Be(99);
        _perTestAuditLog.Should().HaveCount(2);
    }

    [Fact]
    public void ClassFixture_SharedPricingCatalog_CalculatesClaudeSonnetTurnCost()
    {
        // Arrange
        PricingModel claude = _fixture.GetRequiredModel("claude-sonnet-4");

        // Act
        decimal cost = _calculator.CalculateTurnCost(claude, 10_000, 0, 0, 2_000);

        // Assert
        _fixture.FixtureId.Should().NotBeEmpty();
        _fixture.IsDisposed.Should().BeFalse();
        cost.Should().Be(0.06m);
    }

    [Fact]
    public void ClassFixture_SharedPricingCatalog_AppliesCacheDiscountForGeminiPro()
    {
        // Arrange
        PricingModel geminiPro = _fixture.GetRequiredModel("gemini-2.5-pro");

        // Act
        decimal uncachedCost = _calculator.CalculateTurnCost(geminiPro, 10_000, 0, 0, 0);
        decimal cachedReadCost = _calculator.CalculateTurnCost(geminiPro, 0, 0, 10_000, 0);

        // Assert
        uncachedCost.Should().Be(0.0125m);
        cachedReadCost.Should().Be(0.003125m);
        cachedReadCost.Should().BeLessThan(uncachedCost);
    }

    [Fact]
    public void ClassFixture_SharedPricingCatalog_LoadsAllModelsOnceForEntireClass()
    {
        // Arrange
        PricingModel gpt41 = _fixture.GetRequiredModel("gpt-4.1");

        // Act
        decimal cost = _calculator.CalculateTurnCost(gpt41, 5_000, 0, 0, 1_000);

        // Assert
        _fixture.LoadCount.Should().Be(1);
        _fixture.Catalog.Should().HaveCount(4);
        cost.Should().Be(0.018m);
    }
}

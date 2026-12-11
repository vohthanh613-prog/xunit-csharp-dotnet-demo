using AwesomeAssertions;
using FinOpsDemo.Core.Interfaces;
using FinOpsDemo.Core.Models;
using FinOpsDemo.Core.Services;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Xunit;

namespace FinOpsDemo.Tests;

/// <summary>
/// Bài 4: Minh họa cô lập dependency bằng NSubstitute (Mocking)
/// để kiểm thử BudgetMonitoringService mà không cần SQL Server hay dịch vụ gửi cảnh báo thật.
/// </summary>
public sealed class MockingWithNSubstituteTests
{
    private readonly IUsageRepository _repository;
    private readonly IAlertNotifier _notifier;
    private readonly BudgetMonitoringService _service;

    private static readonly PricingModel ClaudeSonnet = new(
        ModelId: "claude-sonnet-4",
        InputPricePerMillionUsd: 3.00m,
        OutputPricePerMillionUsd: 15.00m);

    public MockingWithNSubstituteTests()
    {
        _repository = Substitute.For<IUsageRepository>();
        _notifier = Substitute.For<IAlertNotifier>();
        _service = new BudgetMonitoringService(_repository, _notifier);
    }

    private static UsageRecord CreateSampleUsageRecord(string projectId = "proj-hutech") => new(
        ProjectId: projectId,
        PricingModel: ClaudeSonnet,
        UncachedInputTokens: 10_000,
        CacheWriteTokens: 0,
        CacheReadTokens: 0,
        OutputTokens: 2_000,
        RecordedAtUtc: new DateTimeOffset(2026, 12, 11, 10, 0, 0, TimeSpan.Zero));

    [Fact]
    public async Task RecordUsageAndCheckAsync_MonthlySpendNormal_SavesPricedRecordAndDoesNotNotify()
    {
        // Arrange
        UsageRecord usage = CreateSampleUsageRecord();
        _repository
            .GetMonthlySpendAsync("proj-hutech", 2026, 12, Arg.Any<CancellationToken>())
            .Returns(50.00m);

        // Act
        BudgetStatus status = await _service.RecordUsageAndCheckAsync(
            usage,
            budgetCapUsd: 100.00m,
            warningThresholdPct: 80);

        // Assert
        status.Should().Be(BudgetStatus.Normal);

        await _repository.Received(1).SaveAsync(
            Arg.Is<UsageRecord>(r => r.ProjectId == "proj-hutech" && r.CalculatedCostUsd == 0.06m),
            Arg.Any<CancellationToken>());

        await _notifier.DidNotReceiveWithAnyArgs().NotifyAsync(
            default!,
            default,
            default,
            default,
            default);
    }

    [Fact]
    public async Task RecordUsageAndCheckAsync_MonthlySpendReachesWarning_ReturnsWarningAndNotifiesOnce()
    {
        // Arrange
        UsageRecord usage = CreateSampleUsageRecord();
        _repository
            .GetMonthlySpendAsync("proj-hutech", 2026, 12, Arg.Any<CancellationToken>())
            .Returns(80.00m);

        // Act
        BudgetStatus status = await _service.RecordUsageAndCheckAsync(
            usage,
            budgetCapUsd: 100.00m,
            warningThresholdPct: 80);

        // Assert
        status.Should().Be(BudgetStatus.Warning);

        await _notifier.Received(1).NotifyAsync(
            "proj-hutech",
            BudgetStatus.Warning,
            80.00m,
            100.00m,
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task RecordUsageAndCheckAsync_MonthlySpendExceedsBudgetCap_ReturnsExceededAndNotifiesOnce()
    {
        // Arrange
        UsageRecord usage = CreateSampleUsageRecord();
        _repository
            .GetMonthlySpendAsync("proj-hutech", 2026, 12, Arg.Any<CancellationToken>())
            .Returns(105.50m);

        // Act
        BudgetStatus status = await _service.RecordUsageAndCheckAsync(
            usage,
            budgetCapUsd: 100.00m,
            warningThresholdPct: 80);

        // Assert
        status.Should().Be(BudgetStatus.Exceeded);

        await _notifier.Received(1).NotifyAsync(
            "proj-hutech",
            BudgetStatus.Exceeded,
            105.50m,
            100.00m,
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task RecordUsageAndCheckAsync_RepositoryThrowsOnSave_PropagatesExceptionAndDoesNotNotify()
    {
        // Arrange
        UsageRecord usage = CreateSampleUsageRecord();
        _repository
            .SaveAsync(Arg.Any<UsageRecord>(), Arg.Any<CancellationToken>())
            .ThrowsAsync(new InvalidOperationException("SQL Server connection lost"));

        // Act
        Func<Task> act = () => _service.RecordUsageAndCheckAsync(usage, budgetCapUsd: 100.00m);

        // Assert
        await act.Should()
            .ThrowAsync<InvalidOperationException>()
            .WithMessage("*SQL Server*");

        await _repository.DidNotReceiveWithAnyArgs().GetMonthlySpendAsync(
            default!,
            default,
            default,
            default);

        await _notifier.DidNotReceiveWithAnyArgs().NotifyAsync(
            default!,
            default,
            default,
            default,
            default);
    }

    [Fact]
    public async Task RecordUsageAndCheckAsync_RepositoryThrowsOnReadSpend_PropagatesExceptionAndDoesNotNotify()
    {
        // Arrange
        UsageRecord usage = CreateSampleUsageRecord();
        _repository
            .GetMonthlySpendAsync("proj-hutech", 2026, 12, Arg.Any<CancellationToken>())
            .ThrowsAsync(new TimeoutException("Monthly spend query timed out"));

        // Act
        Func<Task> act = () => _service.RecordUsageAndCheckAsync(usage, budgetCapUsd: 100.00m);

        // Assert
        await act.Should()
            .ThrowAsync<TimeoutException>()
            .WithMessage("*timed out*");

        await _repository.Received(1).SaveAsync(
            Arg.Any<UsageRecord>(),
            Arg.Any<CancellationToken>());

        await _notifier.DidNotReceiveWithAnyArgs().NotifyAsync(
            default!,
            default,
            default,
            default,
            default);
    }
}

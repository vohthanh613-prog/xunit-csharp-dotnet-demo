using FinOpsDemo.Core.Interfaces;
using FinOpsDemo.Core.Models;

namespace FinOpsDemo.Core.Services;

/// <summary>
/// Điều phối quy trình tính chi phí, lưu bản ghi sử dụng và gửi cảnh báo vượt ngân sách.
/// </summary>
public sealed class BudgetMonitoringService
{
    private readonly IUsageRepository _repository;
    private readonly IAlertNotifier _notifier;
    private readonly CostCalculator _costCalculator;
    private readonly BudgetAlertEvaluator _alertEvaluator;

    public BudgetMonitoringService(
        IUsageRepository repository,
        IAlertNotifier notifier,
        CostCalculator? costCalculator = null,
        BudgetAlertEvaluator? alertEvaluator = null)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _notifier = notifier ?? throw new ArgumentNullException(nameof(notifier));
        _costCalculator = costCalculator ?? new CostCalculator();
        _alertEvaluator = alertEvaluator ?? new BudgetAlertEvaluator();
    }

    public async Task<BudgetStatus> RecordUsageAndCheckAsync(
        UsageRecord record,
        decimal budgetCapUsd,
        int warningThresholdPct = 80,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(record);
        ArgumentException.ThrowIfNullOrWhiteSpace(record.ProjectId);

        decimal turnCostUsd = _costCalculator.CalculateTurnCost(
            record.PricingModel,
            record.UncachedInputTokens,
            record.CacheWriteTokens,
            record.CacheReadTokens,
            record.OutputTokens);

        UsageRecord pricedRecord = record with { CalculatedCostUsd = turnCostUsd };
        await _repository.SaveAsync(pricedRecord, ct);

        decimal monthlySpendUsd = await _repository.GetMonthlySpendAsync(
            record.ProjectId,
            record.RecordedAtUtc.Year,
            record.RecordedAtUtc.Month,
            ct);

        BudgetStatus status = _alertEvaluator.Evaluate(monthlySpendUsd, budgetCapUsd, warningThresholdPct);

        if (status is BudgetStatus.Warning or BudgetStatus.Exceeded)
        {
            await _notifier.NotifyAsync(record.ProjectId, status, monthlySpendUsd, budgetCapUsd, ct);
        }

        return status;
    }
}

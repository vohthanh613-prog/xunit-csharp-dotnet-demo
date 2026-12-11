using FinOpsDemo.Core.Models;

namespace FinOpsDemo.Core.Interfaces;

/// <summary>
/// Dịch vụ gửi cảnh báo khi ngân sách API chạm ngưỡng Warning hoặc Exceeded.
/// </summary>
public interface IAlertNotifier
{
    Task NotifyAsync(
        string projectId,
        BudgetStatus status,
        decimal monthlySpendUsd,
        decimal budgetCapUsd,
        CancellationToken ct = default);
}

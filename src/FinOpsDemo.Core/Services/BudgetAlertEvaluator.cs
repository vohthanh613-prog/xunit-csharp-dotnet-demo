using FinOpsDemo.Core.Models;

namespace FinOpsDemo.Core.Services;

/// <summary>
/// Đánh giá trạng thái ngân sách dựa trên mức chi tiêu thực tế và hạn mức cho phép.
/// </summary>
public sealed class BudgetAlertEvaluator
{
    public BudgetStatus Evaluate(
        decimal monthlySpendUsd,
        decimal budgetCapUsd,
        int warningThresholdPct = 80)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(monthlySpendUsd);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(budgetCapUsd);

        if (warningThresholdPct is < 1 or > 100)
        {
            throw new ArgumentOutOfRangeException(
                nameof(warningThresholdPct),
                warningThresholdPct,
                "Warning threshold percentage must be between 1 and 100.");
        }

        if (monthlySpendUsd >= budgetCapUsd)
        {
            return BudgetStatus.Exceeded;
        }

        decimal warningThresholdUsd = budgetCapUsd * (warningThresholdPct / 100m);
        if (monthlySpendUsd >= warningThresholdUsd)
        {
            return BudgetStatus.Warning;
        }

        return BudgetStatus.Normal;
    }
}

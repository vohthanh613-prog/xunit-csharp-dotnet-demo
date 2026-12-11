using FinOpsDemo.Core.Models;

namespace FinOpsDemo.Core.Interfaces;

/// <summary>
/// Kho lưu trữ lịch sử tiêu thụ API (có thể thay thế bằng SQL Server ở thực tế, hoặc Mock khi Unit Test).
/// </summary>
public interface IUsageRepository
{
    Task SaveAsync(UsageRecord record, CancellationToken ct = default);

    Task<decimal> GetMonthlySpendAsync(string projectId, int year, int month, CancellationToken ct = default);
}

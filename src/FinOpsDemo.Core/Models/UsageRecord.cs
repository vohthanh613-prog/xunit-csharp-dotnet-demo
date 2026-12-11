namespace FinOpsDemo.Core.Models;

/// <summary>
/// Bản ghi tiêu thụ token của một lượt gọi API AI thuộc một dự án.
/// </summary>
public sealed record UsageRecord(
    string ProjectId,
    PricingModel PricingModel,
    int UncachedInputTokens,
    int CacheWriteTokens,
    int CacheReadTokens,
    int OutputTokens,
    DateTimeOffset RecordedAtUtc,
    decimal CalculatedCostUsd = 0m);

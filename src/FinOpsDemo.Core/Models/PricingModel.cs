namespace FinOpsDemo.Core.Models;

/// <summary>
/// Bảng giá token của một model AI (đơn vị USD cho mỗi 1.000.000 token).
/// </summary>
public sealed record PricingModel(
    string ModelId,
    decimal InputPricePerMillionUsd,
    decimal OutputPricePerMillionUsd,
    decimal CacheWriteMultiplier = 1.25m,
    decimal CacheReadMultiplier = 0.10m,
    int MinCacheTokens = 1024);

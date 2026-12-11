using FinOpsDemo.Core.Models;

namespace FinOpsDemo.Core.Services;

/// <summary>
/// Bộ tính chi phí mỗi lượt gọi API AI bằng kiểu decimal chính xác tuyệt đối.
/// </summary>
public sealed class CostCalculator
{
    private const decimal TokensPerMillion = 1_000_000m;
    private const decimal StandardInputMultiplier = 1.0m;

    public decimal CalculateTurnCost(
        PricingModel model,
        int uncachedInputTokens,
        int cacheWriteTokens,
        int cacheReadTokens,
        int outputTokens)
    {
        ArgumentNullException.ThrowIfNull(model);
        ArgumentOutOfRangeException.ThrowIfNegative(uncachedInputTokens);
        ArgumentOutOfRangeException.ThrowIfNegative(cacheWriteTokens);
        ArgumentOutOfRangeException.ThrowIfNegative(cacheReadTokens);
        ArgumentOutOfRangeException.ThrowIfNegative(outputTokens);
        ArgumentOutOfRangeException.ThrowIfNegative(model.InputPricePerMillionUsd);
        ArgumentOutOfRangeException.ThrowIfNegative(model.OutputPricePerMillionUsd);
        ArgumentOutOfRangeException.ThrowIfNegative(model.CacheWriteMultiplier);
        ArgumentOutOfRangeException.ThrowIfNegative(model.CacheReadMultiplier);
        ArgumentOutOfRangeException.ThrowIfNegative(model.MinCacheTokens);

        long totalCacheTokens = (long)cacheWriteTokens + cacheReadTokens;
        bool isCacheThresholdMet = totalCacheTokens >= model.MinCacheTokens;

        decimal effectiveWriteMultiplier = isCacheThresholdMet
            ? model.CacheWriteMultiplier
            : StandardInputMultiplier;

        decimal effectiveReadMultiplier = isCacheThresholdMet
            ? model.CacheReadMultiplier
            : StandardInputMultiplier;

        decimal uncachedInputCost = uncachedInputTokens * model.InputPricePerMillionUsd / TokensPerMillion;
        decimal cacheWriteCost = cacheWriteTokens * model.InputPricePerMillionUsd * effectiveWriteMultiplier / TokensPerMillion;
        decimal cacheReadCost = cacheReadTokens * model.InputPricePerMillionUsd * effectiveReadMultiplier / TokensPerMillion;
        decimal outputCost = outputTokens * model.OutputPricePerMillionUsd / TokensPerMillion;

        decimal totalCost = uncachedInputCost + cacheWriteCost + cacheReadCost + outputCost;
        return Math.Round(totalCost, 6, MidpointRounding.AwayFromZero);
    }
}

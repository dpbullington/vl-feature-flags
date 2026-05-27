namespace VL.FeatureFlags.Domain.Interfaces;

/// <summary>
/// Computes a stable, uniformly distributed numeric bucket in [0, 99] from a user ID and
/// flag key. Used exclusively by percentage-rollout evaluation to achieve stable, deterministic
/// results for the same user across process restarts.
/// </summary>
public interface IHashProvider
{
    /// <summary>
    /// Derives a bucket index in the range [0, 99] from the combination of
    /// <paramref name="userId"/> and <paramref name="flagKey"/>.
    /// The result is deterministic: identical inputs always produce the same output.
    /// </summary>
    /// <param name="userId">The stable user identifier.</param>
    /// <param name="flagKey">The feature flag key.</param>
    /// <returns>An integer in [0, 99] representing which bucket the user falls into.</returns>
    int ComputeBucket(string userId, string flagKey);
}

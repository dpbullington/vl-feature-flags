using VL.FeatureFlags.Infrastructure.Hashing;

namespace VL.FeatureFlags.Infrastructure.IntegrationTests.Hashing;

public sealed class Sha256HashProviderTests
{
    private readonly Sha256HashProvider _sut = new();

    [Fact]
    public void ComputeBucket_ReturnsValueInRange()
    {
        var bucket = _sut.ComputeBucket("user-1", "my-flag");
        Assert.InRange(bucket, 0, 99);
    }

    [Fact]
    public void ComputeBucket_SameInputs_AlwaysReturnsSameBucket()
    {
        var b1 = _sut.ComputeBucket("alice", "feature-x");
        var b2 = _sut.ComputeBucket("alice", "feature-x");
        Assert.Equal(b1, b2);
    }

    [Fact]
    public void ComputeBucket_DifferentUsers_DifferentBuckets_StatisticallyLikely()
    {
        // With SHA-256, the first 1000 users should produce many distinct buckets.
        var buckets = Enumerable.Range(0, 1000)
            .Select(i => _sut.ComputeBucket($"user-{i}", "test-flag"))
            .Distinct()
            .Count();

        // Expect at least 90 distinct buckets (out of 100) for 1000 users
        Assert.True(buckets >= 90, $"Expected >= 90 distinct buckets, got {buckets}");
    }

    [Fact]
    public void ComputeBucket_DifferentFlags_ProduceDifferentBuckets()
    {
        // Same user, different flags should yield varied buckets
        var buckets = new[] { "flag-a", "flag-b", "flag-c", "flag-d", "flag-e" }
            .Select(f => _sut.ComputeBucket("alice", f))
            .ToList();

        // At least 2 distinct values from 5 flags
        Assert.True(buckets.Distinct().Count() >= 2);
    }

    [Fact]
    public void ComputeBucket_NullUserId_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => _sut.ComputeBucket(null!, "flag"));
    }

    [Fact]
    public void ComputeBucket_NullFlagKey_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => _sut.ComputeBucket("user", null!));
    }
}

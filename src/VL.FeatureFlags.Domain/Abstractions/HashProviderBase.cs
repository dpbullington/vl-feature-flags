using VL.FeatureFlags.Domain.Interfaces;

namespace VL.FeatureFlags.Domain.Abstractions;

/// <summary>
/// Provides a base implementation of <see cref="IHashProvider"/> that handles the bucket
/// derivation from raw hash bytes. Subclasses supply the hash algorithm via <see cref="ComputeHashBytes"/>.
/// </summary>
public abstract class HashProviderBase : IHashProvider
{
    /// <summary>
    /// Computes a bucket index in [0, 99] by:
    /// <list type="number">
    ///   <item>Concatenating <c>userId:flagKey</c> as UTF-8.</item>
    ///   <item>Hashing the result via <see cref="ComputeHashBytes"/>.</item>
    ///   <item>Interpreting the first four bytes as a big-endian <see cref="uint"/>.</item>
    ///   <item>Taking that value modulo 100.</item>
    /// </list>
    /// </summary>
    /// <inheritdoc />
    public int ComputeBucket(string userId, string flagKey)
    {
        ArgumentNullException.ThrowIfNull(userId, nameof(userId));
        ArgumentNullException.ThrowIfNull(flagKey, nameof(flagKey));

        var input = $"{userId}:{flagKey}";
        var bytes = System.Text.Encoding.UTF8.GetBytes(input);
        var hashBytes = ComputeHashBytes(bytes);

        // Derive a uint from the first 4 bytes (big-endian), then bucket 0–99
        var hashUint = (uint)((hashBytes[0] << 24) | (hashBytes[1] << 16) | (hashBytes[2] << 8) | hashBytes[3]);
        return (int)(hashUint % 100);
    }

    /// <summary>
    /// When overridden in a derived class, computes the raw hash bytes for
    /// <paramref name="inputBytes"/>.
    /// </summary>
    /// <param name="inputBytes">The UTF-8 encoded input to hash.</param>
    /// <returns>A byte array of the hash digest. Must be at least 4 bytes.</returns>
    protected abstract byte[] ComputeHashBytes(byte[] inputBytes);
}

using System.Security.Cryptography;
using VL.FeatureFlags.Domain.Abstractions;

namespace VL.FeatureFlags.Infrastructure.Hashing;

/// <summary>
/// <see cref="VL.FeatureFlags.Domain.Interfaces.IHashProvider"/> implementation backed by SHA-256.
/// SHA-256 is available in the .NET BCL with no additional packages, produces 32 bytes (well above
/// the 4-byte minimum), and is cryptographically uniform — guaranteeing an unbiased bucket distribution
/// across the 0–99 range for percentage rollouts.
/// </summary>
public sealed class Sha256HashProvider : HashProviderBase
{
    /// <summary>
    /// Computes the SHA-256 digest of <paramref name="inputBytes"/>.
    /// </summary>
    /// <param name="inputBytes">The UTF-8 encoded input to hash.</param>
    /// <returns>A 32-byte SHA-256 digest.</returns>
    protected override byte[] ComputeHashBytes(byte[] inputBytes) =>
        SHA256.HashData(inputBytes);
}

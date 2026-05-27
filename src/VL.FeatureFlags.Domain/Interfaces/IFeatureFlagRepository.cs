using VL.FeatureFlags.Domain.Aggregates;
using VL.FeatureFlags.Domain.ValueObjects;

namespace VL.FeatureFlags.Domain.Interfaces;

/// <summary>
/// Defines the persistence contract for <see cref="FeatureFlag"/> aggregates.
/// Implementations may target any backing store (in-memory, JSON file, SQL, etc.).
/// </summary>
public interface IFeatureFlagRepository
{
    /// <summary>
    /// Retrieves a single <see cref="FeatureFlag"/> by its key, or
    /// <see langword="null"/> if it does not exist.
    /// </summary>
    /// <param name="key">The flag key to look up.</param>
    /// <param name="cancellationToken">Propagates notification that the operation should be cancelled.</param>
    /// <returns>
    /// The matching <see cref="FeatureFlag"/>, or <see langword="null"/> if not found.
    /// </returns>
    Task<FeatureFlag?> FindByKeyAsync(FlagKey key, CancellationToken cancellationToken = default);

    /// <summary>Returns all flags held in the repository.</summary>
    /// <param name="cancellationToken">Propagates notification that the operation should be cancelled.</param>
    /// <returns>A read-only collection of all stored flags.</returns>
    Task<IReadOnlyCollection<FeatureFlag>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Persists a <see cref="FeatureFlag"/>. If a flag with the same key already exists
    /// it is replaced; otherwise it is inserted.
    /// </summary>
    /// <param name="flag">The flag to save.</param>
    /// <param name="cancellationToken">Propagates notification that the operation should be cancelled.</param>
    Task SaveAsync(FeatureFlag flag, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes the flag with the given key.
    /// If the flag does not exist the operation succeeds silently.
    /// </summary>
    /// <param name="key">The key of the flag to delete.</param>
    /// <param name="cancellationToken">Propagates notification that the operation should be cancelled.</param>
    /// <returns>
    /// <see langword="true"/> if the flag was found and deleted; <see langword="false"/> otherwise.
    /// </returns>
    Task<bool> DeleteAsync(FlagKey key, CancellationToken cancellationToken = default);

    /// <summary>Determines whether a flag with the given key exists.</summary>
    /// <param name="key">The key to check.</param>
    /// <param name="cancellationToken">Propagates notification that the operation should be cancelled.</param>
    /// <returns><see langword="true"/> if a flag exists; otherwise <see langword="false"/>.</returns>
    Task<bool> ExistsAsync(FlagKey key, CancellationToken cancellationToken = default);
}

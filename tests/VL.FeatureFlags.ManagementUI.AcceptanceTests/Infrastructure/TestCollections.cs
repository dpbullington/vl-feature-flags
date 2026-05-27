namespace VL.FeatureFlags.ManagementUI.AcceptanceTests.Infrastructure;

/// <summary>Constant names for xUnit test collection definitions.</summary>
internal static class TestCollections
{
    /// <summary>Collection name shared by all acceptance tests that use the real browser + server.</summary>
    public const string AcceptanceTests = "AcceptanceTests";
}

/// <summary>
/// Defines the xUnit collection that shares a single <see cref="TestServerFixture"/>
/// across all acceptance tests, keeping server startup cost to one per test run.
/// </summary>
[CollectionDefinition(TestCollections.AcceptanceTests)]
public sealed class AcceptanceTestCollection : ICollectionFixture<TestServerFixture>;

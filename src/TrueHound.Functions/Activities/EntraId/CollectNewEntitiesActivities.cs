using System.Diagnostics;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using TrueHound.Core.Collectors;
using TrueHound.Core.Ingestion;
using TrueHound.Core.Models.Common;
using TrueHound.Core.Models.EntraId;

namespace TrueHound.Functions.Activities.EntraId;

// Generic helper to reduce boilerplate across all activity functions
file static class ActivityHelper
{
    public static async Task<CollectionResult> RunCollectionAsync<T>(
        IEntityCollector<T> collector,
        IKustoIngestionService kustoIngestion,
        string tableName,
        CollectionContext context,
        ILogger logger,
        CancellationToken cancellationToken) where T : ICollectedEntity
    {
        var sw = Stopwatch.StartNew();
        var count = 0;
        var errors = new List<string>();
        try
        {
            await foreach (var batch in collector.CollectBatchedAsync(context, cancellationToken: cancellationToken))
            {
                try { await kustoIngestion.IngestBatchAsync(tableName, batch, context, cancellationToken); count += batch.Count; }
                catch (Exception ex) { logger.LogError(ex, "Ingestion failed for {Table}", tableName); errors.Add($"Ingestion: {ex.Message}"); }
            }
        }
        catch (Exception ex) { logger.LogError(ex, "Collection failed for {Table}", tableName); errors.Add($"Collection: {ex.Message}"); }
        return new CollectionResult { EntityType = tableName, RecordCount = count, Duration = sw.Elapsed, Errors = errors };
    }
}

public class CollectSpAppRoleAssignmentsActivity(IEntityCollector<CollectedSpAppRoleAssignment> c, IKustoIngestionService k, ILogger<CollectSpAppRoleAssignmentsActivity> l)
{
    [Function(nameof(CollectSpAppRoleAssignmentsActivity))]
    public Task<CollectionResult> Run([ActivityTrigger] CollectionContext ctx, CancellationToken ct) =>
        ActivityHelper.RunCollectionAsync(c, k, "SpAppRoleAssignments", ctx, l, ct);
}

public class CollectDomainsActivity(IEntityCollector<CollectedDomain> c, IKustoIngestionService k, ILogger<CollectDomainsActivity> l)
{
    [Function(nameof(CollectDomainsActivity))]
    public Task<CollectionResult> Run([ActivityTrigger] CollectionContext ctx, CancellationToken ct) =>
        ActivityHelper.RunCollectionAsync(c, k, "Domains", ctx, l, ct);
}

public class CollectCrossTenantAccessPoliciesActivity(IEntityCollector<CollectedCrossTenantAccessPolicy> c, IKustoIngestionService k, ILogger<CollectCrossTenantAccessPoliciesActivity> l)
{
    [Function(nameof(CollectCrossTenantAccessPoliciesActivity))]
    public Task<CollectionResult> Run([ActivityTrigger] CollectionContext ctx, CancellationToken ct) =>
        ActivityHelper.RunCollectionAsync(c, k, "CrossTenantAccessPolicies", ctx, l, ct);
}

public class CollectAuthorizationPoliciesActivity(IEntityCollector<CollectedAuthorizationPolicy> c, IKustoIngestionService k, ILogger<CollectAuthorizationPoliciesActivity> l)
{
    [Function(nameof(CollectAuthorizationPoliciesActivity))]
    public Task<CollectionResult> Run([ActivityTrigger] CollectionContext ctx, CancellationToken ct) =>
        ActivityHelper.RunCollectionAsync(c, k, "AuthorizationPolicies", ctx, l, ct);
}

public class CollectDeviceRegisteredOwnersActivity(IEntityCollector<CollectedDeviceRegisteredOwner> c, IKustoIngestionService k, ILogger<CollectDeviceRegisteredOwnersActivity> l)
{
    [Function(nameof(CollectDeviceRegisteredOwnersActivity))]
    public Task<CollectionResult> Run([ActivityTrigger] CollectionContext ctx, CancellationToken ct) =>
        ActivityHelper.RunCollectionAsync(c, k, "DeviceRegisteredOwners", ctx, l, ct);
}

public class CollectDirectoryRoleDefinitionsActivity(IEntityCollector<CollectedDirectoryRoleDefinition> c, IKustoIngestionService k, ILogger<CollectDirectoryRoleDefinitionsActivity> l)
{
    [Function(nameof(CollectDirectoryRoleDefinitionsActivity))]
    public Task<CollectionResult> Run([ActivityTrigger] CollectionContext ctx, CancellationToken ct) =>
        ActivityHelper.RunCollectionAsync(c, k, "DirectoryRoleDefinitions", ctx, l, ct);
}

public class CollectAdministrativeUnitMembershipsActivity(IEntityCollector<CollectedAdministrativeUnitMembership> c, IKustoIngestionService k, ILogger<CollectAdministrativeUnitMembershipsActivity> l)
{
    [Function(nameof(CollectAdministrativeUnitMembershipsActivity))]
    public Task<CollectionResult> Run([ActivityTrigger] CollectionContext ctx, CancellationToken ct) =>
        ActivityHelper.RunCollectionAsync(c, k, "AdministrativeUnitMemberships", ctx, l, ct);
}

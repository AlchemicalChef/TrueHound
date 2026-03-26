using System.Runtime.CompilerServices;
using Microsoft.Extensions.Logging;
using Microsoft.Graph;
using TrueHound.Core.Models.Common;
using TrueHound.Core.Models.EntraId;

namespace TrueHound.Core.Collectors.EntraId;

public class GroupOwnerCollector : IEntityCollector<CollectedGroupOwner>
{
    private readonly GraphServiceClient _graphClient;
    private readonly ILogger<GroupOwnerCollector> _logger;

    public string EntityType => "GroupOwners";

    public GroupOwnerCollector(GraphServiceClient graphClient, ILogger<GroupOwnerCollector> logger)
    { _graphClient = graphClient; _logger = logger; }

    public async IAsyncEnumerable<IReadOnlyList<CollectedGroupOwner>> CollectBatchedAsync(
        CollectionContext context, int batchSize = 1000,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Starting group owner collection for run {RunId}", context.RunId);
        var batch = new List<CollectedGroupOwner>(batchSize);
        var groupIds = await CollectAllIdsAsync(
            ct => _graphClient.Groups.GetAsync(c => { c.QueryParameters.Top = 999; c.QueryParameters.Select = new[] { "id" }; }, ct),
            (response) => _graphClient.Groups.WithUrl(response).GetAsync(cancellationToken: cancellationToken),
            r => r?.Value?.Where(g => g.Id is not null).Select(g => g.Id!) ?? [],
            r => r?.OdataNextLink,
            cancellationToken);

        foreach (var groupId in groupIds)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var owners = await GetOwnersAsync(groupId, context, cancellationToken);
            batch.AddRange(owners);
            while (batch.Count >= batchSize) { yield return batch.GetRange(0, batchSize); batch.RemoveRange(0, batchSize); }
        }
        if (batch.Count > 0) yield return batch.ToList();
    }

    private async Task<List<CollectedGroupOwner>> GetOwnersAsync(string groupId, CollectionContext ctx, CancellationToken ct)
    {
        var result = new List<CollectedGroupOwner>();
        try
        {
            var response = await _graphClient.Groups[groupId].Owners.GetAsync(c => { c.QueryParameters.Top = 999; }, ct);
            if (response?.Value is null) return result;
            foreach (var owner in response.Value)
            {
                if (owner.Id is null) continue;
                result.Add(new CollectedGroupOwner
                {
                    Id = $"{groupId}_{owner.Id}", RunId = ctx.RunId, TenantId = ctx.TenantId,
                    CollectionTimestamp = ctx.CollectionTimestamp, GroupId = groupId, OwnerId = owner.Id,
                    OwnerType = owner.OdataType?.Replace("#microsoft.graph.", "")
                });
            }
            var nextLink = response.OdataNextLink;
            while (!string.IsNullOrEmpty(nextLink))
            {
                ct.ThrowIfCancellationRequested();
                var next = await _graphClient.Groups[groupId].Owners.WithUrl(nextLink).GetAsync(cancellationToken: ct);
                if (next?.Value is null) break;
                foreach (var owner in next.Value)
                {
                    if (owner.Id is null) continue;
                    result.Add(new CollectedGroupOwner
                    {
                        Id = $"{groupId}_{owner.Id}", RunId = ctx.RunId, TenantId = ctx.TenantId,
                        CollectionTimestamp = ctx.CollectionTimestamp, GroupId = groupId, OwnerId = owner.Id,
                        OwnerType = owner.OdataType?.Replace("#microsoft.graph.", "")
                    });
                }
                nextLink = next.OdataNextLink;
            }
        }
        catch (Exception ex) { _logger.LogWarning(ex, "Failed to get owners for group {GroupId}", groupId); }
        return result;
    }

    private static async Task<List<string>> CollectAllIdsAsync<T>(
        Func<CancellationToken, Task<T?>> initialFetch,
        Func<string, Task<T?>> nextFetch,
        Func<T?, IEnumerable<string>> extractIds,
        Func<T?, string?> extractNextLink,
        CancellationToken ct)
    {
        var ids = new List<string>();
        var response = await initialFetch(ct);
        ids.AddRange(extractIds(response));
        var nextLink = extractNextLink(response);
        while (!string.IsNullOrEmpty(nextLink))
        {
            ct.ThrowIfCancellationRequested();
            var next = await nextFetch(nextLink);
            ids.AddRange(extractIds(next));
            nextLink = extractNextLink(next);
        }
        return ids;
    }
}

public class ApplicationOwnerCollector : IEntityCollector<CollectedApplicationOwner>
{
    private readonly GraphServiceClient _graphClient;
    private readonly ILogger<ApplicationOwnerCollector> _logger;

    public string EntityType => "ApplicationOwners";

    public ApplicationOwnerCollector(GraphServiceClient graphClient, ILogger<ApplicationOwnerCollector> logger)
    { _graphClient = graphClient; _logger = logger; }

    public async IAsyncEnumerable<IReadOnlyList<CollectedApplicationOwner>> CollectBatchedAsync(
        CollectionContext context, int batchSize = 1000,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Starting application owner collection for run {RunId}", context.RunId);
        var batch = new List<CollectedApplicationOwner>(batchSize);

        var appIds = new List<string>();
        var response = await _graphClient.Applications.GetAsync(c => { c.QueryParameters.Top = 999; c.QueryParameters.Select = new[] { "id" }; }, cancellationToken);
        if (response?.Value is not null) appIds.AddRange(response.Value.Where(a => a.Id is not null).Select(a => a.Id!));
        var nextLink = response?.OdataNextLink;
        while (!string.IsNullOrEmpty(nextLink))
        {
            cancellationToken.ThrowIfCancellationRequested();
            var next = await _graphClient.Applications.WithUrl(nextLink).GetAsync(cancellationToken: cancellationToken);
            if (next?.Value is null) break;
            appIds.AddRange(next.Value.Where(a => a.Id is not null).Select(a => a.Id!));
            nextLink = next.OdataNextLink;
        }

        foreach (var appId in appIds)
        {
            cancellationToken.ThrowIfCancellationRequested();
            try
            {
                var ownerResponse = await _graphClient.Applications[appId].Owners.GetAsync(c => { c.QueryParameters.Top = 999; }, cancellationToken);
                if (ownerResponse?.Value is null) continue;
                foreach (var owner in ownerResponse.Value)
                {
                    if (owner.Id is null) continue;
                    batch.Add(new CollectedApplicationOwner
                    {
                        Id = $"{appId}_{owner.Id}", RunId = context.RunId, TenantId = context.TenantId,
                        CollectionTimestamp = context.CollectionTimestamp, ApplicationId = appId, OwnerId = owner.Id,
                        OwnerType = owner.OdataType?.Replace("#microsoft.graph.", "")
                    });
                }
            }
            catch (Exception ex) { _logger.LogWarning(ex, "Failed to get owners for app {AppId}", appId); }
            while (batch.Count >= batchSize) { yield return batch.GetRange(0, batchSize); batch.RemoveRange(0, batchSize); }
        }
        if (batch.Count > 0) yield return batch.ToList();
    }
}

public class ServicePrincipalOwnerCollector : IEntityCollector<CollectedServicePrincipalOwner>
{
    private readonly GraphServiceClient _graphClient;
    private readonly ILogger<ServicePrincipalOwnerCollector> _logger;

    public string EntityType => "ServicePrincipalOwners";

    public ServicePrincipalOwnerCollector(GraphServiceClient graphClient, ILogger<ServicePrincipalOwnerCollector> logger)
    { _graphClient = graphClient; _logger = logger; }

    public async IAsyncEnumerable<IReadOnlyList<CollectedServicePrincipalOwner>> CollectBatchedAsync(
        CollectionContext context, int batchSize = 1000,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Starting SP owner collection for run {RunId}", context.RunId);
        var batch = new List<CollectedServicePrincipalOwner>(batchSize);

        var spIds = new List<string>();
        var response = await _graphClient.ServicePrincipals.GetAsync(c => { c.QueryParameters.Top = 999; c.QueryParameters.Select = new[] { "id" }; }, cancellationToken);
        if (response?.Value is not null) spIds.AddRange(response.Value.Where(s => s.Id is not null).Select(s => s.Id!));
        var nextLink = response?.OdataNextLink;
        while (!string.IsNullOrEmpty(nextLink))
        {
            cancellationToken.ThrowIfCancellationRequested();
            var next = await _graphClient.ServicePrincipals.WithUrl(nextLink).GetAsync(cancellationToken: cancellationToken);
            if (next?.Value is null) break;
            spIds.AddRange(next.Value.Where(s => s.Id is not null).Select(s => s.Id!));
            nextLink = next.OdataNextLink;
        }

        foreach (var spId in spIds)
        {
            cancellationToken.ThrowIfCancellationRequested();
            try
            {
                var ownerResponse = await _graphClient.ServicePrincipals[spId].Owners.GetAsync(c => { c.QueryParameters.Top = 999; }, cancellationToken);
                if (ownerResponse?.Value is null) continue;
                foreach (var owner in ownerResponse.Value)
                {
                    if (owner.Id is null) continue;
                    batch.Add(new CollectedServicePrincipalOwner
                    {
                        Id = $"{spId}_{owner.Id}", RunId = context.RunId, TenantId = context.TenantId,
                        CollectionTimestamp = context.CollectionTimestamp, ServicePrincipalId = spId, OwnerId = owner.Id,
                        OwnerType = owner.OdataType?.Replace("#microsoft.graph.", "")
                    });
                }
            }
            catch (Exception ex) { _logger.LogWarning(ex, "Failed to get owners for SP {SpId}", spId); }
            while (batch.Count >= batchSize) { yield return batch.GetRange(0, batchSize); batch.RemoveRange(0, batchSize); }
        }
        if (batch.Count > 0) yield return batch.ToList();
    }
}

using System.Runtime.CompilerServices;
using Microsoft.Extensions.Logging;
using Microsoft.Graph;
using TrueHound.Core.Models.Common;
using TrueHound.Core.Models.EntraId;

namespace TrueHound.Core.Collectors.EntraId;

public class AdministrativeUnitMembershipCollector : IEntityCollector<CollectedAdministrativeUnitMembership>
{
    private readonly GraphServiceClient _graphClient;
    private readonly ILogger<AdministrativeUnitMembershipCollector> _logger;
    public string EntityType => "AdministrativeUnitMemberships";

    public AdministrativeUnitMembershipCollector(GraphServiceClient graphClient, ILogger<AdministrativeUnitMembershipCollector> logger)
    { _graphClient = graphClient; _logger = logger; }

    public async IAsyncEnumerable<IReadOnlyList<CollectedAdministrativeUnitMembership>> CollectBatchedAsync(
        CollectionContext context, int batchSize = 1000,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Starting AU membership collection for run {RunId}", context.RunId);
        var batch = new List<CollectedAdministrativeUnitMembership>(batchSize);

        var auIds = new List<string>();
        var response = await _graphClient.Directory.AdministrativeUnits.GetAsync(c =>
        { c.QueryParameters.Top = 999; c.QueryParameters.Select = new[] { "id" }; }, cancellationToken);
        if (response?.Value is not null) auIds.AddRange(response.Value.Where(a => a.Id is not null).Select(a => a.Id!));
        var nextLink = response?.OdataNextLink;
        while (!string.IsNullOrEmpty(nextLink))
        {
            cancellationToken.ThrowIfCancellationRequested();
            var next = await _graphClient.Directory.AdministrativeUnits.WithUrl(nextLink).GetAsync(cancellationToken: cancellationToken);
            if (next?.Value is null) break;
            auIds.AddRange(next.Value.Where(a => a.Id is not null).Select(a => a.Id!));
            nextLink = next.OdataNextLink;
        }

        foreach (var auId in auIds)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var members = await GetMembersAsync(auId, context, cancellationToken);
            batch.AddRange(members);
            while (batch.Count >= batchSize) { yield return batch.GetRange(0, batchSize); batch.RemoveRange(0, batchSize); }
        }
        if (batch.Count > 0) yield return batch.ToList();
    }

    private async Task<List<CollectedAdministrativeUnitMembership>> GetMembersAsync(
        string auId, CollectionContext ctx, CancellationToken ct)
    {
        var result = new List<CollectedAdministrativeUnitMembership>();
        try
        {
            var response = await _graphClient.Directory.AdministrativeUnits[auId].Members
                .GetAsync(c => { c.QueryParameters.Top = 999; }, ct);
            if (response?.Value is null) return result;
            foreach (var member in response.Value)
            {
                if (member.Id is null) continue;
                result.Add(new CollectedAdministrativeUnitMembership
                {
                    Id = $"{auId}_{member.Id}", RunId = ctx.RunId, TenantId = ctx.TenantId,
                    CollectionTimestamp = ctx.CollectionTimestamp, AdministrativeUnitId = auId, MemberId = member.Id,
                    MemberType = member.OdataType?.Replace("#microsoft.graph.", "")
                });
            }
            var nextLink = response.OdataNextLink;
            while (!string.IsNullOrEmpty(nextLink))
            {
                ct.ThrowIfCancellationRequested();
                var next = await _graphClient.Directory.AdministrativeUnits[auId].Members
                    .WithUrl(nextLink).GetAsync(cancellationToken: ct);
                if (next?.Value is null) break;
                foreach (var member in next.Value)
                {
                    if (member.Id is null) continue;
                    result.Add(new CollectedAdministrativeUnitMembership
                    {
                        Id = $"{auId}_{member.Id}", RunId = ctx.RunId, TenantId = ctx.TenantId,
                        CollectionTimestamp = ctx.CollectionTimestamp, AdministrativeUnitId = auId, MemberId = member.Id,
                        MemberType = member.OdataType?.Replace("#microsoft.graph.", "")
                    });
                }
                nextLink = next.OdataNextLink;
            }
        }
        catch (Exception ex) { _logger.LogWarning(ex, "Failed to get members for AU {AuId}", auId); }
        return result;
    }
}

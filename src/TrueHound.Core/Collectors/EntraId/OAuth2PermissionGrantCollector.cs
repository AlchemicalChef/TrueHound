using System.Runtime.CompilerServices;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Graph;
using Microsoft.Graph.Models;
using TrueHound.Core.Models.Common;
using TrueHound.Core.Models.EntraId;

namespace TrueHound.Core.Collectors.EntraId;

public class OAuth2PermissionGrantCollector : IEntityCollector<CollectedOAuth2PermissionGrant>
{
    private readonly GraphServiceClient _graphClient;
    private readonly ILogger<OAuth2PermissionGrantCollector> _logger;

    public string EntityType => "OAuth2PermissionGrants";

    public OAuth2PermissionGrantCollector(GraphServiceClient graphClient, ILogger<OAuth2PermissionGrantCollector> logger)
    {
        _graphClient = graphClient;
        _logger = logger;
    }

    public async IAsyncEnumerable<IReadOnlyList<CollectedOAuth2PermissionGrant>> CollectBatchedAsync(
        CollectionContext context,
        int batchSize = 1000,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Starting OAuth2 permission grant collection for run {RunId}", context.RunId);
        var batch = new List<CollectedOAuth2PermissionGrant>(batchSize);

        var response = await _graphClient.Oauth2PermissionGrants.GetAsync(config =>
        {
            config.QueryParameters.Top = 999;
        }, cancellationToken);

        if (response?.Value is null) yield break;

        string? nextLink = response.OdataNextLink;
        foreach (var grant in response.Value)
        {
            if (MapGrant(grant, context) is { } collected)
                batch.Add(collected);
            if (batch.Count >= batchSize) { yield return batch.ToList(); batch.Clear(); }
        }

        while (!string.IsNullOrEmpty(nextLink))
        {
            cancellationToken.ThrowIfCancellationRequested();
            var next = await _graphClient.Oauth2PermissionGrants
                .WithUrl(nextLink).GetAsync(cancellationToken: cancellationToken);
            if (next?.Value is null) break;
            foreach (var grant in next.Value)
            {
                if (MapGrant(grant, context) is { } collected)
                    batch.Add(collected);
                if (batch.Count >= batchSize) { yield return batch.ToList(); batch.Clear(); }
            }
            nextLink = next.OdataNextLink;
        }

        if (batch.Count > 0) yield return batch.ToList();
    }

    private CollectedOAuth2PermissionGrant? MapGrant(OAuth2PermissionGrant grant, CollectionContext context)
    {
        try
        {
            return new CollectedOAuth2PermissionGrant
            {
                Id = grant.Id!,
                RunId = context.RunId,
                TenantId = context.TenantId,
                CollectionTimestamp = context.CollectionTimestamp,
                ClientId = grant.ClientId,
                ConsentType = grant.ConsentType,
                PrincipalId = grant.PrincipalId,
                ResourceId = grant.ResourceId,
                Scope = grant.Scope,
                RawJson = RawJsonSanitizer.Serialize(grant)
            };
        }
        catch (Exception ex) { _logger.LogWarning(ex, "Failed to map OAuth2 grant {Id}", grant.Id); return null; }
    }
}

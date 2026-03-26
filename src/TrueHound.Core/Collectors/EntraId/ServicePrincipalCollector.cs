using System.Runtime.CompilerServices;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Graph;
using Microsoft.Graph.Models;
using TrueHound.Core.Models.Common;
using TrueHound.Core.Models.EntraId;

namespace TrueHound.Core.Collectors.EntraId;

public class ServicePrincipalCollector : IEntityCollector<CollectedServicePrincipal>
{
    private readonly GraphServiceClient _graphClient;
    private readonly ILogger<ServicePrincipalCollector> _logger;

    public string EntityType => "ServicePrincipals";

    public ServicePrincipalCollector(GraphServiceClient graphClient, ILogger<ServicePrincipalCollector> logger)
    {
        _graphClient = graphClient;
        _logger = logger;
    }

    public async IAsyncEnumerable<IReadOnlyList<CollectedServicePrincipal>> CollectBatchedAsync(
        CollectionContext context,
        int batchSize = 1000,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Starting service principal collection for run {RunId}", context.RunId);
        var batch = new List<CollectedServicePrincipal>(batchSize);

        var response = await _graphClient.ServicePrincipals.GetAsync(config =>
        {
            config.QueryParameters.Top = 999;
            config.QueryParameters.Select = new[]
            {
                "id", "appId", "displayName", "servicePrincipalType",
                "accountEnabled", "appOwnerOrganizationId", "signInAudience",
                "createdDateTime", "keyCredentials", "passwordCredentials",
                "servicePrincipalNames", "tags", "alternativeNames",
                "appRoles", "oauth2PermissionScopes", "replyUrls",
                "preferredTokenSigningKeyThumbprint"
            };
        }, cancellationToken);

        if (response?.Value is null) yield break;

        string? nextLink = response.OdataNextLink;
        foreach (var sp in response.Value)
        {
            if (MapServicePrincipal(sp, context) is { } collected)
                batch.Add(collected);
            if (batch.Count >= batchSize) { yield return batch.ToList(); batch.Clear(); }
        }

        while (!string.IsNullOrEmpty(nextLink))
        {
            cancellationToken.ThrowIfCancellationRequested();
            var next = await _graphClient.ServicePrincipals.WithUrl(nextLink).GetAsync(cancellationToken: cancellationToken);
            if (next?.Value is null) break;
            foreach (var sp in next.Value)
            {
                if (MapServicePrincipal(sp, context) is { } collected)
                    batch.Add(collected);
                if (batch.Count >= batchSize) { yield return batch.ToList(); batch.Clear(); }
            }
            nextLink = next.OdataNextLink;
        }

        if (batch.Count > 0) yield return batch.ToList();
    }

    private CollectedServicePrincipal? MapServicePrincipal(ServicePrincipal sp, CollectionContext context)
    {
        try
        {
            return new CollectedServicePrincipal
            {
                Id = sp.Id!,
                RunId = context.RunId,
                TenantId = context.TenantId,
                CollectionTimestamp = context.CollectionTimestamp,
                AppId = sp.AppId,
                DisplayName = sp.DisplayName,
                ServicePrincipalType = sp.ServicePrincipalType,
                AccountEnabled = sp.AccountEnabled,
                AppOwnerOrganizationId = sp.AppOwnerOrganizationId?.ToString(),
                SignInAudience = sp.SignInAudience,
                // CreatedDateTime not on ServicePrincipal in SDK v5.103.0; available via RawJson
                CreatedDateTime = null,
                KeyCredentials = SerializeElement(sp.KeyCredentials),
                PasswordCredentials = SerializeElement(sp.PasswordCredentials),
                ServicePrincipalNames = sp.ServicePrincipalNames?.ToList(),
                Tags = sp.Tags?.ToList(),
                AlternativeNames = sp.AlternativeNames?.ToList(),
                AppRoles = SerializeElement(sp.AppRoles),
                Oauth2PermissionScopes = SerializeElement(sp.Oauth2PermissionScopes),
                ReplyUrls = SerializeElement(sp.ReplyUrls),
                PreferredTokenSigningKeyThumbprint = sp.PreferredTokenSigningKeyThumbprint,
                RawJson = RawJsonSanitizer.SanitizeAndSerialize(sp)
            };
        }
        catch (Exception ex) { _logger.LogWarning(ex, "Failed to map SP {Id}", sp.Id); return null; }
    }

    private static JsonElement? SerializeElement(object? obj) =>
        obj is null ? null : JsonSerializer.Deserialize<JsonElement>(JsonSerializer.Serialize(obj));
}

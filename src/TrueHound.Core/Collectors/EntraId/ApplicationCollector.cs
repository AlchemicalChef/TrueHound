using System.Runtime.CompilerServices;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Graph;
using Microsoft.Graph.Models;
using TrueHound.Core.Models.Common;
using TrueHound.Core.Models.EntraId;

namespace TrueHound.Core.Collectors.EntraId;

public class ApplicationCollector : IEntityCollector<CollectedApplication>
{
    private readonly GraphServiceClient _graphClient;
    private readonly ILogger<ApplicationCollector> _logger;

    public string EntityType => "Applications";

    public ApplicationCollector(GraphServiceClient graphClient, ILogger<ApplicationCollector> logger)
    {
        _graphClient = graphClient;
        _logger = logger;
    }

    public async IAsyncEnumerable<IReadOnlyList<CollectedApplication>> CollectBatchedAsync(
        CollectionContext context,
        int batchSize = 1000,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Starting application collection for run {RunId}", context.RunId);
        var batch = new List<CollectedApplication>(batchSize);

        var response = await _graphClient.Applications.GetAsync(config =>
        {
            config.QueryParameters.Top = 999;
            config.QueryParameters.Select = new[]
            {
                "id", "appId", "displayName", "signInAudience",
                "createdDateTime", "keyCredentials", "passwordCredentials",
                "requiredResourceAccess", "appRoles", "api", "web",
                "publicClient", "isFallbackPublicClient", "identifierUris"
            };
        }, cancellationToken);

        if (response?.Value is null) yield break;

        string? nextLink = response.OdataNextLink;
        foreach (var app in response.Value)
        {
            if (MapApplication(app, context) is { } collected)
                batch.Add(collected);
            if (batch.Count >= batchSize) { yield return batch.ToList(); batch.Clear(); }
        }

        while (!string.IsNullOrEmpty(nextLink))
        {
            cancellationToken.ThrowIfCancellationRequested();
            var next = await _graphClient.Applications.WithUrl(nextLink).GetAsync(cancellationToken: cancellationToken);
            if (next?.Value is null) break;
            foreach (var app in next.Value)
            {
                if (MapApplication(app, context) is { } collected)
                    batch.Add(collected);
                if (batch.Count >= batchSize) { yield return batch.ToList(); batch.Clear(); }
            }
            nextLink = next.OdataNextLink;
        }

        if (batch.Count > 0) yield return batch.ToList();
    }

    private CollectedApplication? MapApplication(Application app, CollectionContext context)
    {
        try
        {
            return new CollectedApplication
            {
                Id = app.Id!,
                RunId = context.RunId,
                TenantId = context.TenantId,
                CollectionTimestamp = context.CollectionTimestamp,
                AppId = app.AppId,
                DisplayName = app.DisplayName,
                SignInAudience = app.SignInAudience,
                CreatedDateTime = app.CreatedDateTime?.UtcDateTime,
                KeyCredentials = SerializeElement(app.KeyCredentials),
                PasswordCredentials = SerializeElement(app.PasswordCredentials),
                RequiredResourceAccess = SerializeElement(app.RequiredResourceAccess),
                AppRoles = SerializeElement(app.AppRoles),
                Api = SerializeElement(app.Api),
                Web = SerializeElement(app.Web),
                PublicClient = SerializeElement(app.PublicClient),
                IsFallbackPublicClient = app.IsFallbackPublicClient,
                IdentifierUris = app.IdentifierUris?.ToList(),
                RawJson = RawJsonSanitizer.SanitizeAndSerialize(app)
            };
        }
        catch (Exception ex) { _logger.LogWarning(ex, "Failed to map application {Id}", app.Id); return null; }
    }

    private static JsonElement? SerializeElement(object? obj) =>
        obj is null ? null : JsonSerializer.Deserialize<JsonElement>(JsonSerializer.Serialize(obj));
}

using System.Runtime.CompilerServices;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Graph;
using Microsoft.Graph.Models;
using TrueHound.Core.Models.Common;
using TrueHound.Core.Models.EntraId;

namespace TrueHound.Core.Collectors.EntraId;

public class ConditionalAccessPolicyCollector : IEntityCollector<CollectedConditionalAccessPolicy>
{
    private readonly GraphServiceClient _graphClient;
    private readonly ILogger<ConditionalAccessPolicyCollector> _logger;

    public string EntityType => "ConditionalAccessPolicies";

    public ConditionalAccessPolicyCollector(GraphServiceClient graphClient, ILogger<ConditionalAccessPolicyCollector> logger)
    {
        _graphClient = graphClient;
        _logger = logger;
    }

    public async IAsyncEnumerable<IReadOnlyList<CollectedConditionalAccessPolicy>> CollectBatchedAsync(
        CollectionContext context,
        int batchSize = 1000,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Starting conditional access policy collection for run {RunId}", context.RunId);
        var batch = new List<CollectedConditionalAccessPolicy>(batchSize);

        var response = await _graphClient.Identity.ConditionalAccess.Policies.GetAsync(config =>
        {
            config.QueryParameters.Top = 999;
        }, cancellationToken);

        if (response?.Value is null) yield break;

        foreach (var policy in response.Value)
        {
            if (MapPolicy(policy, context) is { } collected)
                batch.Add(collected);
        }

        // CA policies are typically < 1000 so pagination is rare, but handle it
        var nextLink = response.OdataNextLink;
        while (!string.IsNullOrEmpty(nextLink))
        {
            cancellationToken.ThrowIfCancellationRequested();
            var next = await _graphClient.Identity.ConditionalAccess.Policies
                .WithUrl(nextLink).GetAsync(cancellationToken: cancellationToken);
            if (next?.Value is null) break;
            foreach (var policy in next.Value)
            {
                if (MapPolicy(policy, context) is { } collected)
                    batch.Add(collected);
            }
            nextLink = next.OdataNextLink;
        }

        if (batch.Count > 0) yield return batch.ToList();
    }

    private CollectedConditionalAccessPolicy? MapPolicy(ConditionalAccessPolicy policy, CollectionContext context)
    {
        try
        {
            return new CollectedConditionalAccessPolicy
            {
                Id = policy.Id!,
                RunId = context.RunId,
                TenantId = context.TenantId,
                CollectionTimestamp = context.CollectionTimestamp,
                DisplayName = policy.DisplayName,
                State = policy.State?.ToString(),
                Conditions = SerializeElement(policy.Conditions),
                GrantControls = SerializeElement(policy.GrantControls),
                SessionControls = SerializeElement(policy.SessionControls),
                CreatedDateTime = policy.CreatedDateTime?.UtcDateTime,
                ModifiedDateTime = policy.ModifiedDateTime?.UtcDateTime,
                RawJson = RawJsonSanitizer.Serialize(policy)
            };
        }
        catch (Exception ex) { _logger.LogWarning(ex, "Failed to map CA policy {Id}", policy.Id); return null; }
    }

    private static JsonElement? SerializeElement(object? obj) =>
        obj is null ? null : JsonSerializer.Deserialize<JsonElement>(JsonSerializer.Serialize(obj));
}

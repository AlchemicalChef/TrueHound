using System.Runtime.CompilerServices;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Graph;
using Microsoft.Graph.Models;
using TrueHound.Core.Models.Common;
using TrueHound.Core.Models.EntraId;

namespace TrueHound.Core.Collectors.EntraId;

public class GroupCollector : IEntityCollector<CollectedGroup>
{
    private readonly GraphServiceClient _graphClient;
    private readonly ILogger<GroupCollector> _logger;

    public string EntityType => "Groups";

    public GroupCollector(GraphServiceClient graphClient, ILogger<GroupCollector> logger)
    {
        _graphClient = graphClient;
        _logger = logger;
    }

    public async IAsyncEnumerable<IReadOnlyList<CollectedGroup>> CollectBatchedAsync(
        CollectionContext context,
        int batchSize = 1000,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Starting group collection for run {RunId}", context.RunId);
        var batch = new List<CollectedGroup>(batchSize);

        var response = await _graphClient.Groups.GetAsync(config =>
        {
            config.QueryParameters.Top = 999;
            config.QueryParameters.Select = new[]
            {
                "id", "displayName", "description", "groupTypes",
                "securityEnabled", "mailEnabled", "isAssignableToRole",
                "membershipRule", "visibility", "createdDateTime",
                "onPremisesSyncEnabled", "onPremisesSecurityIdentifier",
                "onPremisesDomainName", "onPremisesSamAccountName",
                "onPremisesLastSyncDateTime", "writebackConfiguration",
                "resourceProvisioningOptions"
            };
        }, cancellationToken);

        if (response?.Value is null) yield break;

        string? nextLink = response.OdataNextLink;
        foreach (var group in response.Value)
        {
            if (MapGroup(group, context) is { } collected)
                batch.Add(collected);
            if (batch.Count >= batchSize) { yield return batch.ToList(); batch.Clear(); }
        }

        while (!string.IsNullOrEmpty(nextLink))
        {
            cancellationToken.ThrowIfCancellationRequested();
            var next = await _graphClient.Groups.WithUrl(nextLink).GetAsync(cancellationToken: cancellationToken);
            if (next?.Value is null) break;
            foreach (var group in next.Value)
            {
                if (MapGroup(group, context) is { } collected)
                    batch.Add(collected);
                if (batch.Count >= batchSize) { yield return batch.ToList(); batch.Clear(); }
            }
            nextLink = next.OdataNextLink;
        }

        if (batch.Count > 0) yield return batch.ToList();
    }

    private CollectedGroup? MapGroup(Group group, CollectionContext context)
    {
        try
        {
            return new CollectedGroup
            {
                Id = group.Id!,
                RunId = context.RunId,
                TenantId = context.TenantId,
                CollectionTimestamp = context.CollectionTimestamp,
                DisplayName = group.DisplayName,
                Description = group.Description,
                GroupTypes = group.GroupTypes?.ToList(),
                SecurityEnabled = group.SecurityEnabled,
                MailEnabled = group.MailEnabled,
                IsAssignableToRole = group.IsAssignableToRole,
                MembershipRule = group.MembershipRule,
                Visibility = group.Visibility,
                CreatedDateTime = group.CreatedDateTime?.UtcDateTime,
                OnPremisesSyncEnabled = group.OnPremisesSyncEnabled,
                OnPremisesSecurityIdentifier = group.OnPremisesSecurityIdentifier,
                OnPremisesDomainName = group.OnPremisesDomainName,
                OnPremisesSamAccountName = group.OnPremisesSamAccountName,
                OnPremisesLastSyncDateTime = group.OnPremisesLastSyncDateTime?.UtcDateTime,
                // writebackConfiguration is in RawJson; not a typed property in SDK v5.103.0
                WritebackConfiguration = group.AdditionalData?.TryGetValue("writebackConfiguration", out var wb) == true
                    ? RawJsonSanitizer.Serialize(wb) : null,
                ResourceProvisioningOptions = group.ResourceProvisioningOptions?.ToList(),
                RawJson = RawJsonSanitizer.Serialize(group)
            };
        }
        catch (Exception ex) { _logger.LogWarning(ex, "Failed to map group {Id}", group.Id); return null; }
    }
}

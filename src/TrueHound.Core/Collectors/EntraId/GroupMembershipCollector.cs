using System.Runtime.CompilerServices;
using Microsoft.Extensions.Logging;
using Microsoft.Graph;
using TrueHound.Core.Models.Common;
using TrueHound.Core.Models.EntraId;

namespace TrueHound.Core.Collectors.EntraId;

public class GroupMembershipCollector : IEntityCollector<CollectedGroupMembership>
{
    private readonly GraphServiceClient _graphClient;
    private readonly ILogger<GroupMembershipCollector> _logger;

    public string EntityType => "GroupMemberships";

    public GroupMembershipCollector(GraphServiceClient graphClient, ILogger<GroupMembershipCollector> logger)
    {
        _graphClient = graphClient;
        _logger = logger;
    }

    public async IAsyncEnumerable<IReadOnlyList<CollectedGroupMembership>> CollectBatchedAsync(
        CollectionContext context,
        int batchSize = 1000,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Starting group membership collection for run {RunId}", context.RunId);
        var batch = new List<CollectedGroupMembership>(batchSize);

        var groupIds = await GetAllGroupIdsAsync(cancellationToken);
        _logger.LogInformation("Enumerating memberships for {Count} groups", groupIds.Count);

        foreach (var groupId in groupIds)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var members = await GetGroupMembersAsync(groupId, context, cancellationToken);
            batch.AddRange(members);

            while (batch.Count >= batchSize)
            {
                yield return batch.GetRange(0, batchSize);
                batch.RemoveRange(0, batchSize);
            }
        }

        if (batch.Count > 0) yield return batch.ToList();
    }

    private async Task<List<string>> GetAllGroupIdsAsync(CancellationToken cancellationToken)
    {
        var groupIds = new List<string>();
        var response = await _graphClient.Groups.GetAsync(config =>
        {
            config.QueryParameters.Top = 999;
            config.QueryParameters.Select = new[] { "id" };
        }, cancellationToken);

        if (response?.Value is null) return groupIds;

        groupIds.AddRange(response.Value.Where(g => g.Id is not null).Select(g => g.Id!));
        var nextLink = response.OdataNextLink;

        while (!string.IsNullOrEmpty(nextLink))
        {
            cancellationToken.ThrowIfCancellationRequested();
            var next = await _graphClient.Groups.WithUrl(nextLink).GetAsync(cancellationToken: cancellationToken);
            if (next?.Value is null) break;
            groupIds.AddRange(next.Value.Where(g => g.Id is not null).Select(g => g.Id!));
            nextLink = next.OdataNextLink;
        }

        return groupIds;
    }

    private async Task<List<CollectedGroupMembership>> GetGroupMembersAsync(
        string groupId, CollectionContext context, CancellationToken cancellationToken)
    {
        var members = new List<CollectedGroupMembership>();
        try
        {
            var response = await _graphClient.Groups[groupId].Members.GetAsync(config =>
            {
                config.QueryParameters.Top = 999;
                config.QueryParameters.Select = new[] { "id" };
            }, cancellationToken);

            if (response?.Value is null) return members;

            foreach (var member in response.Value)
            {
                if (member.Id is null) continue;
                members.Add(new CollectedGroupMembership
                {
                    Id = $"{groupId}_{member.Id}",
                    RunId = context.RunId,
                    TenantId = context.TenantId,
                    CollectionTimestamp = context.CollectionTimestamp,
                    GroupId = groupId,
                    MemberId = member.Id,
                    MemberType = member.OdataType?.Replace("#microsoft.graph.", "")
                });
            }

            var nextLink = response.OdataNextLink;
            while (!string.IsNullOrEmpty(nextLink))
            {
                cancellationToken.ThrowIfCancellationRequested();
                var next = await _graphClient.Groups[groupId].Members
                    .WithUrl(nextLink).GetAsync(cancellationToken: cancellationToken);
                if (next?.Value is null) break;
                foreach (var member in next.Value)
                {
                    if (member.Id is null) continue;
                    members.Add(new CollectedGroupMembership
                    {
                        Id = $"{groupId}_{member.Id}",
                        RunId = context.RunId,
                        TenantId = context.TenantId,
                        CollectionTimestamp = context.CollectionTimestamp,
                        GroupId = groupId,
                        MemberId = member.Id,
                        MemberType = member.OdataType?.Replace("#microsoft.graph.", "")
                    });
                }
                nextLink = next.OdataNextLink;
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to enumerate members for group {GroupId}", groupId);
        }

        return members;
    }
}

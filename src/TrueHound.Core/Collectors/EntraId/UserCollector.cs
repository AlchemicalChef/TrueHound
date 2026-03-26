using System.Runtime.CompilerServices;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Graph;
using Microsoft.Graph.Models;
using TrueHound.Core.Models.Common;
using TrueHound.Core.Models.EntraId;

namespace TrueHound.Core.Collectors.EntraId;

public class UserCollector : IEntityCollector<CollectedUser>
{
    private readonly GraphServiceClient _graphClient;
    private readonly ILogger<UserCollector> _logger;

    private static readonly string[] SelectProperties =
    [
        "id", "userPrincipalName", "displayName", "mail",
        "accountEnabled", "userType", "createdDateTime",
        "onPremisesSyncEnabled", "onPremisesSecurityIdentifier",
        "onPremisesSamAccountName", "onPremisesDomainName",
        "onPremisesImmutableId", "onPremisesDistinguishedName",
        "onPremisesUserPrincipalName", "onPremisesLastSyncDateTime",
        "onPremisesExtensionAttributes",
        "passwordPolicies", "lastPasswordChangeDateTime",
        "proxyAddresses", "signInActivity"
    ];

    public string EntityType => "Users";

    public UserCollector(GraphServiceClient graphClient, ILogger<UserCollector> logger)
    {
        _graphClient = graphClient;
        _logger = logger;
    }

    public async IAsyncEnumerable<IReadOnlyList<CollectedUser>> CollectBatchedAsync(
        CollectionContext context,
        int batchSize = 1000,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Starting user collection for run {RunId}", context.RunId);

        var batch = new List<CollectedUser>(batchSize);
        string? nextLink = null;

        var response = await _graphClient.Users.GetAsync(config =>
        {
            config.QueryParameters.Top = 120; // Max page size when requesting signInActivity
            config.QueryParameters.Select = SelectProperties;
            config.QueryParameters.Count = true;
            config.Headers.Add("ConsistencyLevel", "eventual");
        }, cancellationToken);

        if (response?.Value is null)
        {
            _logger.LogWarning("No users returned from Graph API");
            yield break;
        }

        foreach (var user in response.Value)
        {
            var collected = MapUser(user, context);
            if (collected is not null)
                batch.Add(collected);

            if (batch.Count >= batchSize)
            {
                _logger.LogDebug("Yielding batch of {Count} users", batch.Count);
                yield return batch.ToList();
                batch.Clear();
            }
        }

        nextLink = response.OdataNextLink;

        while (!string.IsNullOrEmpty(nextLink))
        {
            cancellationToken.ThrowIfCancellationRequested();

            var nextResponse = await _graphClient.Users
                .WithUrl(nextLink)
                .GetAsync(config =>
                {
                    config.Headers.Add("ConsistencyLevel", "eventual");
                }, cancellationToken);

            if (nextResponse?.Value is null)
                break;

            foreach (var user in nextResponse.Value)
            {
                var collected = MapUser(user, context);
                if (collected is not null)
                    batch.Add(collected);

                if (batch.Count >= batchSize)
                {
                    _logger.LogDebug("Yielding batch of {Count} users", batch.Count);
                    yield return batch.ToList();
                    batch.Clear();
                }
            }

            nextLink = nextResponse.OdataNextLink;
        }

        if (batch.Count > 0)
        {
            _logger.LogDebug("Yielding final batch of {Count} users", batch.Count);
            yield return batch.ToList();
        }

        _logger.LogInformation("User collection completed for run {RunId}", context.RunId);
    }

    private CollectedUser? MapUser(User user, CollectionContext context)
    {
        try
        {
            return new CollectedUser
            {
                Id = user.Id ?? throw new InvalidOperationException("User ID is null"),
                RunId = context.RunId,
                TenantId = context.TenantId,
                CollectionTimestamp = context.CollectionTimestamp,
                UserPrincipalName = user.UserPrincipalName,
                DisplayName = user.DisplayName,
                Mail = user.Mail,
                AccountEnabled = user.AccountEnabled,
                UserType = user.UserType,
                CreatedDateTime = user.CreatedDateTime?.UtcDateTime,
                OnPremisesSyncEnabled = user.OnPremisesSyncEnabled,
                OnPremisesSecurityIdentifier = user.OnPremisesSecurityIdentifier,
                OnPremisesSamAccountName = user.OnPremisesSamAccountName,
                OnPremisesDomainName = user.OnPremisesDomainName,
                OnPremisesImmutableId = user.OnPremisesImmutableId,
                OnPremisesDistinguishedName = user.OnPremisesDistinguishedName,
                OnPremisesUserPrincipalName = user.OnPremisesUserPrincipalName,
                OnPremisesLastSyncDateTime = user.OnPremisesLastSyncDateTime?.UtcDateTime,
                OnPremisesExtensionAttributes = RawJsonSanitizer.Serialize(user.OnPremisesExtensionAttributes),
                PasswordPolicies = user.PasswordPolicies,
                LastPasswordChangeDateTime = user.LastPasswordChangeDateTime?.UtcDateTime,
                ProxyAddresses = RawJsonSanitizer.Serialize(user.ProxyAddresses),
                LastSignInDateTime = user.SignInActivity?.LastSignInDateTime?.UtcDateTime,
                LastNonInteractiveSignInDateTime = user.SignInActivity?.LastNonInteractiveSignInDateTime?.UtcDateTime,
                RawJson = RawJsonSanitizer.Serialize(user)
            };
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to map user {UserId}", user.Id);
            return null;
        }
    }

}

using System.Runtime.CompilerServices;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Graph;
using Microsoft.Graph.Models;
using TrueHound.Core.Models.Common;
using TrueHound.Core.Models.EntraId;

namespace TrueHound.Core.Collectors.EntraId;

public class DomainCollector : IEntityCollector<CollectedDomain>
{
    private readonly GraphServiceClient _graphClient;
    private readonly ILogger<DomainCollector> _logger;
    public string EntityType => "Domains";

    public DomainCollector(GraphServiceClient graphClient, ILogger<DomainCollector> logger)
    { _graphClient = graphClient; _logger = logger; }

    public async IAsyncEnumerable<IReadOnlyList<CollectedDomain>> CollectBatchedAsync(
        CollectionContext context, int batchSize = 1000,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Starting domain collection for run {RunId}", context.RunId);
        var batch = new List<CollectedDomain>(batchSize);

        var response = await _graphClient.Domains.GetAsync(config =>
        {
            config.QueryParameters.Top = 999;
        }, cancellationToken);
        if (response?.Value is null) yield break;

        var allDomains = new List<Microsoft.Graph.Models.Domain>(response.Value);
        var nextLink = response.OdataNextLink;
        while (!string.IsNullOrEmpty(nextLink))
        {
            cancellationToken.ThrowIfCancellationRequested();
            var next = await _graphClient.Domains.WithUrl(nextLink).GetAsync(cancellationToken: cancellationToken);
            if (next?.Value is null) break;
            allDomains.AddRange(next.Value);
            nextLink = next.OdataNextLink;
        }

        foreach (var domain in allDomains)
        {
            try
            {
                JsonElement? federationConfig = null;
                if (string.Equals(domain.AuthenticationType, "Federated", StringComparison.OrdinalIgnoreCase))
                {
                    try
                    {
                        var fedConfig = await _graphClient.Domains[domain.Id].FederationConfiguration
                            .GetAsync(cancellationToken: cancellationToken);
                        federationConfig = RawJsonSanitizer.Serialize(fedConfig?.Value);
                    }
                    catch (Exception ex) { _logger.LogWarning(ex, "Failed to get federation config for {Domain}", domain.Id); }
                }

                batch.Add(new CollectedDomain
                {
                    Id = domain.Id ?? throw new InvalidOperationException("Domain ID is null"),
                    RunId = context.RunId,
                    TenantId = context.TenantId,
                    CollectionTimestamp = context.CollectionTimestamp,
                    DomainName = domain.Id,
                    AuthenticationType = domain.AuthenticationType,
                    IsDefault = domain.IsDefault,
                    IsVerified = domain.IsVerified,
                    SupportedServices = domain.SupportedServices?.ToList(),
                    FederationConfiguration = federationConfig,
                    RawJson = RawJsonSanitizer.Serialize(domain)
                });
            }
            catch (Exception ex) { _logger.LogWarning(ex, "Failed to map domain {Id}", domain.Id); }
        }

        if (batch.Count > 0) yield return batch.ToList();
    }
}

public class CrossTenantAccessPolicyCollector : IEntityCollector<CollectedCrossTenantAccessPolicy>
{
    private readonly GraphServiceClient _graphClient;
    private readonly ILogger<CrossTenantAccessPolicyCollector> _logger;
    public string EntityType => "CrossTenantAccessPolicies";

    public CrossTenantAccessPolicyCollector(GraphServiceClient graphClient, ILogger<CrossTenantAccessPolicyCollector> logger)
    { _graphClient = graphClient; _logger = logger; }

    public async IAsyncEnumerable<IReadOnlyList<CollectedCrossTenantAccessPolicy>> CollectBatchedAsync(
        CollectionContext context, int batchSize = 1000,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Starting cross-tenant access policy collection for run {RunId}", context.RunId);
        var batch = new List<CollectedCrossTenantAccessPolicy>(batchSize);

        var response = await _graphClient.Policies.CrossTenantAccessPolicy.Partners
            .GetAsync(config => { config.QueryParameters.Top = 999; }, cancellationToken);

        if (response?.Value is null) yield break;

        foreach (var partner in response.Value)
        {
            try
            {
                batch.Add(new CollectedCrossTenantAccessPolicy
                {
                    Id = partner.TenantId?.ToString() ?? "unknown",
                    RunId = context.RunId,
                    TenantId = context.TenantId,
                    CollectionTimestamp = context.CollectionTimestamp,
                    PartnerTenantId = partner.TenantId?.ToString(),
                    B2bCollaborationInbound = RawJsonSanitizer.Serialize(partner.B2bCollaborationInbound),
                    B2bCollaborationOutbound = RawJsonSanitizer.Serialize(partner.B2bCollaborationOutbound),
                    B2bDirectConnectInbound = RawJsonSanitizer.Serialize(partner.B2bDirectConnectInbound),
                    B2bDirectConnectOutbound = RawJsonSanitizer.Serialize(partner.B2bDirectConnectOutbound),
                    AutomaticUserConsentSettings = RawJsonSanitizer.Serialize(partner.AutomaticUserConsentSettings),
                    IsInMultiTenantOrganization = partner.IsInMultiTenantOrganization,
                    RawJson = RawJsonSanitizer.Serialize(partner)
                });
            }
            catch (Exception ex) { _logger.LogWarning(ex, "Failed to map partner {TenantId}", partner.TenantId); }
        }

        var nextLink = response.OdataNextLink;
        while (!string.IsNullOrEmpty(nextLink))
        {
            cancellationToken.ThrowIfCancellationRequested();
            var next = await _graphClient.Policies.CrossTenantAccessPolicy.Partners
                .WithUrl(nextLink).GetAsync(cancellationToken: cancellationToken);
            if (next?.Value is null) break;
            foreach (var partner in next.Value)
            {
                try
                {
                    batch.Add(new CollectedCrossTenantAccessPolicy
                    {
                        Id = partner.TenantId?.ToString() ?? "unknown",
                        RunId = context.RunId,
                        TenantId = context.TenantId,
                        CollectionTimestamp = context.CollectionTimestamp,
                        PartnerTenantId = partner.TenantId?.ToString(),
                        B2bCollaborationInbound = RawJsonSanitizer.Serialize(partner.B2bCollaborationInbound),
                        B2bCollaborationOutbound = RawJsonSanitizer.Serialize(partner.B2bCollaborationOutbound),
                        B2bDirectConnectInbound = RawJsonSanitizer.Serialize(partner.B2bDirectConnectInbound),
                        B2bDirectConnectOutbound = RawJsonSanitizer.Serialize(partner.B2bDirectConnectOutbound),
                        AutomaticUserConsentSettings = RawJsonSanitizer.Serialize(partner.AutomaticUserConsentSettings),
                        IsInMultiTenantOrganization = partner.IsInMultiTenantOrganization,
                        RawJson = RawJsonSanitizer.Serialize(partner)
                    });
                }
                catch (Exception ex) { _logger.LogWarning(ex, "Failed to map partner {TenantId}", partner.TenantId); }
            }
            nextLink = next.OdataNextLink;
        }

        if (batch.Count > 0) yield return batch.ToList();
    }
}

public class AuthorizationPolicyCollector : IEntityCollector<CollectedAuthorizationPolicy>
{
    private readonly GraphServiceClient _graphClient;
    private readonly ILogger<AuthorizationPolicyCollector> _logger;
    public string EntityType => "AuthorizationPolicies";

    public AuthorizationPolicyCollector(GraphServiceClient graphClient, ILogger<AuthorizationPolicyCollector> logger)
    { _graphClient = graphClient; _logger = logger; }

    public async IAsyncEnumerable<IReadOnlyList<CollectedAuthorizationPolicy>> CollectBatchedAsync(
        CollectionContext context, int batchSize = 1000,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Starting authorization policy collection for run {RunId}", context.RunId);

        var response = await _graphClient.Policies.AuthorizationPolicy.GetAsync(cancellationToken: cancellationToken);
        if (response is null) yield break;

        var result = new CollectedAuthorizationPolicy
        {
            Id = response.Id ?? "authorizationPolicy",
            RunId = context.RunId,
            TenantId = context.TenantId,
            CollectionTimestamp = context.CollectionTimestamp,
            AllowEmailVerifiedUsersToJoinOrganization = response.AllowEmailVerifiedUsersToJoinOrganization,
            AllowInvitesFrom = response.AllowInvitesFrom?.ToString(),
            GuestUserRoleId = response.GuestUserRoleId?.ToString(),
            // Not a typed property in SDK v5.103.0; extract from AdditionalData
            PermissionGrantPolicyIdsAssignedToDefaultUserRole = response.AdditionalData?.TryGetValue("permissionGrantPolicyIdsAssignedToDefaultUserRole", out var pgp) == true
                ? RawJsonSanitizer.Serialize(pgp) : null,
            DefaultUserRolePermissions = RawJsonSanitizer.Serialize(response.DefaultUserRolePermissions),
            RawJson = RawJsonSanitizer.Serialize(response)
        };

        yield return new List<CollectedAuthorizationPolicy> { result };
    }
}

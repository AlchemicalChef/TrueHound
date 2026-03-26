using Microsoft.Azure.Functions.Worker;
using Microsoft.DurableTask;
using Microsoft.Extensions.Logging;
using TrueHound.Core.Models.Common;
using TrueHound.Functions.Activities.EntraId;

namespace TrueHound.Functions.Orchestrators;

public static class CollectionOrchestrator
{
    [Function(nameof(CollectionOrchestrator))]
    public static async Task<CollectionSummary> RunOrchestrator(
        [OrchestrationTrigger] TaskOrchestrationContext context)
    {
        var logger = context.CreateReplaySafeLogger(nameof(CollectionOrchestrator));
        var input = context.GetInput<CollectionContext>()
            ?? throw new InvalidOperationException("CollectionContext input is required");

        // Set CollectionTimestamp deterministically in the orchestrator, not the trigger
        input.CollectionTimestamp = context.CurrentUtcDateTime;

        var summary = new CollectionSummary
        {
            RunId = input.RunId,
            StartedAt = context.CurrentUtcDateTime
        };

        var retryOptions = new TaskOptions(
            new TaskRetryOptions(new RetryPolicy(
                maxNumberOfAttempts: 3,
                firstRetryInterval: TimeSpan.FromSeconds(30),
                backoffCoefficient: 2.0,
                maxRetryInterval: TimeSpan.FromMinutes(5))));

        logger.LogInformation("Starting collection orchestration for run {RunId}", input.RunId);

        // Phase 1: Entra ID collection — fan out all collectors in parallel
        var entraIdTasks = new List<Task<CollectionResult>>
        {
            context.CallActivityAsync<CollectionResult>(nameof(CollectUsersActivity), input, retryOptions),
            context.CallActivityAsync<CollectionResult>(nameof(CollectGroupsActivity), input, retryOptions),
            context.CallActivityAsync<CollectionResult>(nameof(CollectGroupMembershipsActivity), input, retryOptions),
            context.CallActivityAsync<CollectionResult>(nameof(CollectApplicationsActivity), input, retryOptions),
            context.CallActivityAsync<CollectionResult>(nameof(CollectAppRoleAssignmentsActivity), input, retryOptions),
            context.CallActivityAsync<CollectionResult>(nameof(CollectServicePrincipalsActivity), input, retryOptions),
            context.CallActivityAsync<CollectionResult>(nameof(CollectDirectoryRolesActivity), input, retryOptions),
            context.CallActivityAsync<CollectionResult>(nameof(CollectDirectoryRoleAssignmentsActivity), input, retryOptions),
            context.CallActivityAsync<CollectionResult>(nameof(CollectDevicesActivity), input, retryOptions),
            context.CallActivityAsync<CollectionResult>(nameof(CollectConditionalAccessPoliciesActivity), input, retryOptions),
            context.CallActivityAsync<CollectionResult>(nameof(CollectAdministrativeUnitsActivity), input, retryOptions),
            context.CallActivityAsync<CollectionResult>(nameof(CollectOAuth2PermissionGrantsActivity), input, retryOptions),
            context.CallActivityAsync<CollectionResult>(nameof(CollectPimEligibleRoleAssignmentsActivity), input, retryOptions),
            context.CallActivityAsync<CollectionResult>(nameof(CollectNamedLocationsActivity), input, retryOptions),
            context.CallActivityAsync<CollectionResult>(nameof(CollectGroupOwnersActivity), input, retryOptions),
            context.CallActivityAsync<CollectionResult>(nameof(CollectApplicationOwnersActivity), input, retryOptions),
            context.CallActivityAsync<CollectionResult>(nameof(CollectServicePrincipalOwnersActivity), input, retryOptions),
            context.CallActivityAsync<CollectionResult>(nameof(CollectSpAppRoleAssignmentsActivity), input, retryOptions),
            context.CallActivityAsync<CollectionResult>(nameof(CollectDomainsActivity), input, retryOptions),
            context.CallActivityAsync<CollectionResult>(nameof(CollectCrossTenantAccessPoliciesActivity), input, retryOptions),
            context.CallActivityAsync<CollectionResult>(nameof(CollectAuthorizationPoliciesActivity), input, retryOptions),
            context.CallActivityAsync<CollectionResult>(nameof(CollectDeviceRegisteredOwnersActivity), input, retryOptions),
            context.CallActivityAsync<CollectionResult>(nameof(CollectDirectoryRoleDefinitionsActivity), input, retryOptions),
            context.CallActivityAsync<CollectionResult>(nameof(CollectAdministrativeUnitMembershipsActivity), input, retryOptions),
        };

        var entraIdResults = await Task.WhenAll(entraIdTasks);
        summary.AddResults("EntraId", entraIdResults);

        logger.LogInformation(
            "Entra ID collection completed: {TotalRecords} records, {TotalErrors} errors",
            entraIdResults.Sum(r => r.RecordCount),
            entraIdResults.Sum(r => r.Errors.Count));

        // Phase 2: ARM discovery (subscriptions + management groups) — to be added
        // Phase 3: Per-subscription ARM collection via sub-orchestrators — to be added

        summary.CompletedAt = context.CurrentUtcDateTime;

        logger.LogInformation(
            "Collection orchestration completed for run {RunId}: {TotalRecords} total records, {TotalErrors} total errors",
            input.RunId, summary.TotalRecords, summary.TotalErrors);

        return summary;
    }
}

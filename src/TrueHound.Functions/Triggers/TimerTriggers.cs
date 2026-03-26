using Microsoft.Azure.Functions.Worker;
using Microsoft.DurableTask.Client;
using Microsoft.Extensions.Logging;
using TrueHound.Core.Models.Common;

namespace TrueHound.Functions.Triggers;

public class TimerTriggers
{
    private readonly ILogger<TimerTriggers> _logger;

    public TimerTriggers(ILogger<TimerTriggers> logger)
    {
        _logger = logger;
    }

    [Function("ScheduledCollection")]
    public async Task RunScheduled(
        [TimerTrigger("%TrueHound:Collection:TimerSchedule%")] TimerInfo timer,
        [DurableClient] DurableTaskClient client)
    {
        // Guard against duplicate runs — skip if a collection is already in progress
        var instances = client.GetAllInstancesAsync(
            new OrchestrationQuery
            {
                Statuses = [OrchestrationRuntimeStatus.Running, OrchestrationRuntimeStatus.Pending]
            });

        await foreach (var instance in instances)
        {
            if (instance.Name == nameof(Orchestrators.CollectionOrchestrator))
            {
                _logger.LogWarning(
                    "Skipping scheduled collection — orchestration {InstanceId} is already running",
                    instance.InstanceId);
                return;
            }
        }

        var runId = Guid.NewGuid().ToString("N");
        var tenantId = Environment.GetEnvironmentVariable("AZURE_TENANT_ID")
            ?? throw new InvalidOperationException("AZURE_TENANT_ID environment variable is not set");

        _logger.LogInformation(
            "Scheduled collection triggered. RunId: {RunId}, TenantId: {TenantId}",
            runId, tenantId);

        var input = new CollectionContext
        {
            RunId = runId,
            TenantId = tenantId
        };

        var instanceId = await client.ScheduleNewOrchestrationInstanceAsync(
            nameof(Orchestrators.CollectionOrchestrator), input);

        _logger.LogInformation(
            "Started orchestration instance {InstanceId} for run {RunId}",
            instanceId, runId);
    }
}

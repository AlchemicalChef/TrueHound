using System.Net;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.DurableTask.Client;
using Microsoft.Extensions.Logging;
using TrueHound.Core.Models.Common;

namespace TrueHound.Functions.Triggers;

public class HttpTriggers
{
    private readonly ILogger<HttpTriggers> _logger;

    public HttpTriggers(ILogger<HttpTriggers> logger)
    {
        _logger = logger;
    }

    [Function("StartCollection")]
    public async Task<HttpResponseData> StartCollection(
        [HttpTrigger(AuthorizationLevel.Function, "post", Route = "collection/start")] HttpRequestData req,
        [DurableClient] DurableTaskClient client)
    {
        var runId = Guid.NewGuid().ToString("N");
        var tenantId = Environment.GetEnvironmentVariable("AZURE_TENANT_ID")
            ?? throw new InvalidOperationException("AZURE_TENANT_ID environment variable is not set");

        var input = new CollectionContext
        {
            RunId = runId,
            TenantId = tenantId
        };

        var instanceId = await client.ScheduleNewOrchestrationInstanceAsync(
            nameof(Orchestrators.CollectionOrchestrator), input);

        _logger.LogInformation(
            "On-demand collection started. InstanceId: {InstanceId}, RunId: {RunId}",
            instanceId, runId);

        var response = req.CreateResponse(HttpStatusCode.Accepted);
        await response.WriteAsJsonAsync(new
        {
            instanceId,
            runId,
            statusUrl = $"/api/collection/status/{instanceId}"
        });

        return response;
    }

    [Function("CollectionStatus")]
    public async Task<HttpResponseData> GetStatus(
        [HttpTrigger(AuthorizationLevel.Function, "get", Route = "collection/status/{instanceId}")] HttpRequestData req,
        [DurableClient] DurableTaskClient client,
        string instanceId)
    {
        var metadata = await client.GetInstanceAsync(instanceId);

        if (metadata is null)
        {
            var notFound = req.CreateResponse(HttpStatusCode.NotFound);
            await notFound.WriteAsJsonAsync(new { error = "Instance not found" });
            return notFound;
        }

        var response = req.CreateResponse(HttpStatusCode.OK);
        await response.WriteAsJsonAsync(new
        {
            instanceId = metadata.InstanceId,
            runtimeStatus = metadata.RuntimeStatus.ToString(),
            createdAt = metadata.CreatedAt,
            lastUpdatedAt = metadata.LastUpdatedAt
        });

        return response;
    }
}

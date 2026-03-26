using System.Runtime.CompilerServices;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Graph;
using Microsoft.Graph.Models;
using TrueHound.Core.Models.Common;
using TrueHound.Core.Models.EntraId;

namespace TrueHound.Core.Collectors.EntraId;

public class DeviceCollector : IEntityCollector<CollectedDevice>
{
    private readonly GraphServiceClient _graphClient;
    private readonly ILogger<DeviceCollector> _logger;

    public string EntityType => "Devices";

    public DeviceCollector(GraphServiceClient graphClient, ILogger<DeviceCollector> logger)
    {
        _graphClient = graphClient;
        _logger = logger;
    }

    public async IAsyncEnumerable<IReadOnlyList<CollectedDevice>> CollectBatchedAsync(
        CollectionContext context,
        int batchSize = 1000,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Starting device collection for run {RunId}", context.RunId);
        var batch = new List<CollectedDevice>(batchSize);

        var response = await _graphClient.Devices.GetAsync(config =>
        {
            config.QueryParameters.Top = 999;
            config.QueryParameters.Select = new[]
            {
                "id", "displayName", "deviceId", "operatingSystem",
                "operatingSystemVersion", "trustType", "accountEnabled",
                "isCompliant", "isManaged", "approximateLastSignInDateTime",
                "onPremisesSyncEnabled", "onPremisesSecurityIdentifier"
            };
        }, cancellationToken);

        if (response?.Value is null) yield break;

        string? nextLink = response.OdataNextLink;
        foreach (var device in response.Value)
        {
            if (MapDevice(device, context) is { } collected)
                batch.Add(collected);
            if (batch.Count >= batchSize) { yield return batch.ToList(); batch.Clear(); }
        }

        while (!string.IsNullOrEmpty(nextLink))
        {
            cancellationToken.ThrowIfCancellationRequested();
            var next = await _graphClient.Devices.WithUrl(nextLink).GetAsync(cancellationToken: cancellationToken);
            if (next?.Value is null) break;
            foreach (var device in next.Value)
            {
                if (MapDevice(device, context) is { } collected)
                    batch.Add(collected);
                if (batch.Count >= batchSize) { yield return batch.ToList(); batch.Clear(); }
            }
            nextLink = next.OdataNextLink;
        }

        if (batch.Count > 0) yield return batch.ToList();
    }

    private CollectedDevice? MapDevice(Device device, CollectionContext context)
    {
        try
        {
            return new CollectedDevice
            {
                Id = device.Id!,
                RunId = context.RunId,
                TenantId = context.TenantId,
                CollectionTimestamp = context.CollectionTimestamp,
                DisplayName = device.DisplayName,
                DeviceId = device.DeviceId,
                OperatingSystem = device.OperatingSystem,
                OperatingSystemVersion = device.OperatingSystemVersion,
                TrustType = device.TrustType,
                AccountEnabled = device.AccountEnabled,
                IsCompliant = device.IsCompliant,
                IsManaged = device.IsManaged,
                ApproximateLastSignInDateTime = device.ApproximateLastSignInDateTime?.UtcDateTime,
                OnPremisesSyncEnabled = device.OnPremisesSyncEnabled,
                OnPremisesSecurityIdentifier = device.OnPremisesSecurityIdentifier,
                RawJson = RawJsonSanitizer.Serialize(device)
            };
        }
        catch (Exception ex) { _logger.LogWarning(ex, "Failed to map device {Id}", device.Id); return null; }
    }
}

using System.Runtime.CompilerServices;
using Microsoft.Extensions.Logging;
using Microsoft.Graph;
using TrueHound.Core.Models.Common;
using TrueHound.Core.Models.EntraId;

namespace TrueHound.Core.Collectors.EntraId;

public class DeviceRegisteredOwnerCollector : IEntityCollector<CollectedDeviceRegisteredOwner>
{
    private readonly GraphServiceClient _graphClient;
    private readonly ILogger<DeviceRegisteredOwnerCollector> _logger;
    public string EntityType => "DeviceRegisteredOwners";

    public DeviceRegisteredOwnerCollector(GraphServiceClient graphClient, ILogger<DeviceRegisteredOwnerCollector> logger)
    { _graphClient = graphClient; _logger = logger; }

    public async IAsyncEnumerable<IReadOnlyList<CollectedDeviceRegisteredOwner>> CollectBatchedAsync(
        CollectionContext context, int batchSize = 1000,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Starting device registered owner collection for run {RunId}", context.RunId);
        var batch = new List<CollectedDeviceRegisteredOwner>(batchSize);

        var deviceIds = new List<string>();
        var response = await _graphClient.Devices.GetAsync(c =>
        { c.QueryParameters.Top = 999; c.QueryParameters.Select = new[] { "id" }; }, cancellationToken);
        if (response?.Value is not null) deviceIds.AddRange(response.Value.Where(d => d.Id is not null).Select(d => d.Id!));
        var nextLink = response?.OdataNextLink;
        while (!string.IsNullOrEmpty(nextLink))
        {
            cancellationToken.ThrowIfCancellationRequested();
            var next = await _graphClient.Devices.WithUrl(nextLink).GetAsync(cancellationToken: cancellationToken);
            if (next?.Value is null) break;
            deviceIds.AddRange(next.Value.Where(d => d.Id is not null).Select(d => d.Id!));
            nextLink = next.OdataNextLink;
        }

        foreach (var deviceId in deviceIds)
        {
            cancellationToken.ThrowIfCancellationRequested();
            try
            {
                var ownerResponse = await _graphClient.Devices[deviceId].RegisteredOwners
                    .GetAsync(c => { c.QueryParameters.Top = 999; }, cancellationToken);
                if (ownerResponse?.Value is null) continue;
                foreach (var owner in ownerResponse.Value)
                {
                    if (owner.Id is null) continue;
                    batch.Add(new CollectedDeviceRegisteredOwner
                    {
                        Id = $"{deviceId}_{owner.Id}", RunId = context.RunId, TenantId = context.TenantId,
                        CollectionTimestamp = context.CollectionTimestamp, DeviceId = deviceId, OwnerId = owner.Id,
                        OwnerType = owner.OdataType?.Replace("#microsoft.graph.", "")
                    });
                }
                var innerNextLink = ownerResponse.OdataNextLink;
                while (!string.IsNullOrEmpty(innerNextLink))
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    var next = await _graphClient.Devices[deviceId].RegisteredOwners
                        .WithUrl(innerNextLink).GetAsync(cancellationToken: cancellationToken);
                    if (next?.Value is null) break;
                    foreach (var owner in next.Value)
                    {
                        if (owner.Id is null) continue;
                        batch.Add(new CollectedDeviceRegisteredOwner
                        {
                            Id = $"{deviceId}_{owner.Id}", RunId = context.RunId, TenantId = context.TenantId,
                            CollectionTimestamp = context.CollectionTimestamp, DeviceId = deviceId, OwnerId = owner.Id,
                            OwnerType = owner.OdataType?.Replace("#microsoft.graph.", "")
                        });
                    }
                    innerNextLink = next.OdataNextLink;
                }
            }
            catch (Exception ex) { _logger.LogWarning(ex, "Failed to get owners for device {DeviceId}", deviceId); }
            while (batch.Count >= batchSize) { yield return batch.GetRange(0, batchSize); batch.RemoveRange(0, batchSize); }
        }
        if (batch.Count > 0) yield return batch.ToList();
    }
}

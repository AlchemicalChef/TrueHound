using System.Text.Json;
using System.Text.Json.Serialization;

namespace TrueHound.Core.Models.Common;

public abstract class CollectedEntityBase : ICollectedEntity
{
    public required string Id { get; set; }
    public DateTime CollectionTimestamp { get; set; }
    public required string RunId { get; set; }
    public required string TenantId { get; set; }

    [JsonPropertyName("RawJson")]
    public JsonElement? RawJson { get; set; }
}

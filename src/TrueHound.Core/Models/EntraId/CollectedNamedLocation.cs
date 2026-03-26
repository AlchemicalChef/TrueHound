using System.Text.Json;
using TrueHound.Core.Models.Common;

namespace TrueHound.Core.Models.EntraId;

public class CollectedNamedLocation : CollectedEntityBase
{
    public string? DisplayName { get; set; }
    public string? LocationType { get; set; }
    public bool? IsTrusted { get; set; }
    public JsonElement? CountriesAndRegions { get; set; }
    public JsonElement? IpRanges { get; set; }
}

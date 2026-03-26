using System.Text.Json;
using TrueHound.Core.Models.Common;

namespace TrueHound.Core.Models.EntraId;

public class CollectedConditionalAccessPolicy : CollectedEntityBase
{
    public string? DisplayName { get; set; }
    public string? State { get; set; }
    public JsonElement? Conditions { get; set; }
    public JsonElement? GrantControls { get; set; }
    public JsonElement? SessionControls { get; set; }
    public DateTime? CreatedDateTime { get; set; }
    public DateTime? ModifiedDateTime { get; set; }
}

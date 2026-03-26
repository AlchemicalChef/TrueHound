using TrueHound.Core.Models.Common;

namespace TrueHound.Core.Models.EntraId;

public class CollectedGroupMembership : CollectedEntityBase
{
    public required string GroupId { get; set; }
    public required string MemberId { get; set; }
    public string? MemberType { get; set; }
}

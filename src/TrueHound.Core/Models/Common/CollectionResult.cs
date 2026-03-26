namespace TrueHound.Core.Models.Common;

public class CollectionResult
{
    public required string EntityType { get; set; }
    public int RecordCount { get; set; }
    public TimeSpan Duration { get; set; }
    public List<string> Errors { get; set; } = [];
    public bool Success => Errors.Count == 0;
}

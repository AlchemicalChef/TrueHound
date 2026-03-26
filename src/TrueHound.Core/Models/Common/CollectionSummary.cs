namespace TrueHound.Core.Models.Common;

public class CollectionSummary
{
    public required string RunId { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime CompletedAt { get; set; }
    public List<CollectionResult> Results { get; set; } = [];
    public int TotalRecords => Results.Sum(r => r.RecordCount);
    public int TotalErrors => Results.Sum(r => r.Errors.Count);
    public bool Success => TotalErrors == 0;

    public void AddResults(string phase, IEnumerable<CollectionResult> results)
    {
        Results.AddRange(results);
    }
}

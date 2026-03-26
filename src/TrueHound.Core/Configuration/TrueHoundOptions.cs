namespace TrueHound.Core.Configuration;

public class TrueHoundOptions
{
    public const string SectionName = "TrueHound";

    public KustoOptions Kusto { get; set; } = new();
    public CollectionOptions Collection { get; set; } = new();
}

public class KustoOptions
{
    public string ClusterUri { get; set; } = string.Empty;
    public string IngestionUri { get; set; } = string.Empty;
    public string Database { get; set; } = string.Empty;
    public int BatchSize { get; set; } = 1000;
}

public class CollectionOptions
{
    public string? TimerSchedule { get; set; } = "0 0 */4 * * *";
    public List<string>? SubscriptionFilter { get; set; }
}

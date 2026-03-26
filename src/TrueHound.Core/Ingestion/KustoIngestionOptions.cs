namespace TrueHound.Core.Ingestion;

public class KustoIngestionOptions
{
    public string ClusterUri { get; set; } = string.Empty;
    public string IngestionUri { get; set; } = string.Empty;
    public string Database { get; set; } = string.Empty;
    public int BatchSize { get; set; } = 1000;
}

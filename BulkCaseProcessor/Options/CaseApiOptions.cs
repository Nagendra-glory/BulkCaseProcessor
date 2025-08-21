namespace BulkCaseProcessor.Options
{
    public sealed class CaseApiOptions
    {
        public string BaseUrl { get; set; } = string.Empty;     // e.g., https://your-host
        public string RelativePath { get; set; } = "/api/v1/case";
        public string? ApiKey { get; set; }                     // if you need Bearer or similar
    }
}

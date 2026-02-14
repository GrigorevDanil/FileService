namespace FileService.Infrastructure.S3;

public record S3Options
{
    public string Endpoint { get; init; } = string.Empty;

    public string ExternalEndpoint { get; init; } = string.Empty;

    public bool UseExternalEndpoint { get; init; } = true;

    public string AccessKey { get; init; } = string.Empty;

    public string SecretKey { get; init; } = string.Empty;

    public bool WithSsl { get; init; }

    public IReadOnlyList<string> RequiredBuckets { get; init; } = [];

    public int UploadUrlExpirationMinutes { get; init; } = 1;

    public int DownloadUrlExpirationHours { get; init; } = 24;

    public int MaxConcurrentRequests { get; init; } = 20;

    public long RecommendedChunksSizeBytes { get; init; } = 10_485_760;

    public int MaxChunks { get; init; } = 100;
}
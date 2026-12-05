using Tails.Application.Options;

namespace Tails.Infrastructure.Files;

public static class MinioConnectionStringParser
{
    public static MinioOptions Parse(string connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new ArgumentException("MinIO connection string is not configured", nameof(connectionString));

        var values = connectionString
            .Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(part => part.Split('=', 2, StringSplitOptions.TrimEntries))
            .Where(parts => parts.Length == 2)
            .ToDictionary(parts => parts[0], parts => parts[1], StringComparer.OrdinalIgnoreCase);

        if (!values.TryGetValue("Endpoint", out var endpoint) || string.IsNullOrWhiteSpace(endpoint))
            throw new ArgumentException("MinIO connection string must contain Endpoint");

        if (!values.TryGetValue("AccessKey", out var accessKey) || string.IsNullOrWhiteSpace(accessKey))
            throw new ArgumentException("MinIO connection string must contain AccessKey");

        if (!values.TryGetValue("SecretKey", out var secretKey) || string.IsNullOrWhiteSpace(secretKey))
            throw new ArgumentException("MinIO connection string must contain SecretKey");

        var useSsl = values.TryGetValue("UseSsl", out var useSslValue)
                     && bool.TryParse(useSslValue, out var parsedUseSsl)
                     && parsedUseSsl;

        return new MinioOptions
        {
            Endpoint = endpoint,
            AccessKey = accessKey,
            SecretKey = secretKey,
            UseSsl = useSsl
        };
    }
}
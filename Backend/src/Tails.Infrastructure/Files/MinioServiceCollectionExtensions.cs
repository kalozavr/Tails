using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Minio;
using Tails.Application.Files;
using Tails.Application.Options;

namespace Tails.Infrastructure.Files;

public static class MinioServiceCollectionExtensions
{
    public static IServiceCollection AddMinioFileStorage(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Minio")
            ?? throw new InvalidOperationException("Connection string 'Minio' is not configured");

        var parsedOptions = MinioConnectionStringParser.Parse(connectionString);

        services.Configure<MinioOptions>(options =>
        {
            options.Endpoint = parsedOptions.Endpoint;
            options.AccessKey = parsedOptions.AccessKey;
            options.SecretKey = parsedOptions.SecretKey;
            options.UseSsl = parsedOptions.UseSsl;
            options.PresignedUrlExpirySeconds = parsedOptions.PresignedUrlExpirySeconds;
        });

        services.AddSingleton<IMinioClient>(serviceProvider =>
        {
            var options = serviceProvider.GetRequiredService<IOptions<MinioOptions>>().Value;

            return new MinioClient()
                .WithEndpoint(options.Endpoint)
                .WithCredentials(options.AccessKey, options.SecretKey)
                .WithSSL(options.UseSsl)
                .Build();
        });

        services.AddScoped<IFilesProvider, MinioProvider>();

        return services;
    }
}
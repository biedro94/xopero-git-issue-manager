using GitIssueManager.Core.Domain.Enums;
using GitIssueManager.Core.Exceptions;
using GitIssueManager.Core.Ports;
using GitIssueManager.Infrastructure.Adapters.Bitbucket;
using GitIssueManager.Infrastructure.Adapters.Github;
using GitIssueManager.Infrastructure.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace GitIssueManager.Infrastructure.Factories;

public sealed class GitServiceFactory : IGitServiceFactory
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IOptionsSnapshot<GitServiceOptions> _gitServiceOptions;
    private readonly ILoggerFactory _loggerFactory;

    private static readonly IReadOnlyCollection<GitServiceType> SupportedServices = new[]
    {
        GitServiceType.GitHub,
        GitServiceType.Bitbucket
    };

    public GitServiceFactory(
        IHttpClientFactory httpClientFactory,
        IOptionsSnapshot<GitServiceOptions> gitServiceOptions,
        ILoggerFactory loggerFactory)
    {
        _httpClientFactory = httpClientFactory ?? throw new ArgumentNullException(nameof(httpClientFactory));
        _gitServiceOptions = gitServiceOptions ?? throw new ArgumentNullException(nameof(gitServiceOptions));
        _loggerFactory = loggerFactory ?? throw new ArgumentNullException(nameof(loggerFactory));
    }

    public IGitServiceRepository CreateService(GitServiceType serviceType)
    {
        if (!SupportedServices.Contains(serviceType))
        {
            throw new GitServiceException(
                $"Git service type '{serviceType}' is not supported. Supported services: {string.Join(", ", SupportedServices)}");
        }

        var serviceName = serviceType.ToString();
        var options = _gitServiceOptions.Get(serviceName);

        ValidateOptions(options, serviceName);

        var httpClient = _httpClientFactory.CreateClient($"GitService_{serviceName}");

        return serviceType switch
        {
            GitServiceType.GitHub => new GitHubService(
                httpClient,
                options,
                _loggerFactory.CreateLogger<GitHubService>()),

            GitServiceType.Bitbucket => new BitbucketService(
                httpClient,
                options,
                _loggerFactory.CreateLogger<BitbucketService>()),

            _ => throw new GitServiceException($"No implementation found for service type: {serviceType}")
        };
    }

    public IReadOnlyCollection<GitServiceType> GetSupportedServices()
    {
        return SupportedServices;
    }

    private static void ValidateOptions(GitServiceOptions options, string serviceName)
    {
        if (options == null)
        {
            throw new GitServiceException(
                $"Configuration for '{serviceName}' service is missing. Please check your appsettings.json");
        }

        if (string.IsNullOrWhiteSpace(options.BaseUrl))
        {
            throw new GitServiceException($"BaseUrl is required for '{serviceName}' service configuration");
        }

        if (string.IsNullOrWhiteSpace(options.Token))
        {
            throw new GitServiceException($"Token is required for '{serviceName}' service configuration");
        }

        if (!Uri.TryCreate(options.BaseUrl, UriKind.Absolute, out _))
        {
            throw new GitServiceException(
                $"BaseUrl '{options.BaseUrl}' is not a valid URI for '{serviceName}' service");
        }
    }
}
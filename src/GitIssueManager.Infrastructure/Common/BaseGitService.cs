using System.Net;
using System.Text;
using System.Text.Json;
using GitIssueManager.Core.Domain;
using GitIssueManager.Core.Domain.Enums;
using GitIssueManager.Core.Exceptions;
using GitIssueManager.Core.Ports;
using GitIssueManager.Infrastructure.Configuration;
using Microsoft.Extensions.Logging;

namespace GitIssueManager.Infrastructure.Common;

public abstract class BaseGitService : IGitServiceRepository
{
    protected readonly HttpClient HttpClient;
    protected readonly GitServiceOptions Options;
    protected readonly ILogger Logger;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        WriteIndented = false
    };

    public abstract GitServiceType ServiceType { get; }

    protected BaseGitService(HttpClient httpClient, GitServiceOptions options, ILogger logger)
    {
        HttpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        Options = options ?? throw new ArgumentNullException(nameof(options));
        Logger = logger ?? throw new ArgumentNullException(nameof(logger));

        ConfigureHttpClient();
    }

    public abstract Task<Issue> CreateIssueAsync(string repository, Core.Application.DTOs.CreateIssueRequest request,
        CancellationToken cancellationToken = default);

    public abstract Task<Issue> UpdateIssueAsync(string repository, string issueId,
        Core.Application.DTOs.UpdateIssueRequest request, CancellationToken cancellationToken = default);

    public abstract Task<Issue> CloseIssueAsync(string repository, string issueId,
        CancellationToken cancellationToken = default);

    public abstract Task<Issue> GetIssueAsync(string repository, string issueId,
        CancellationToken cancellationToken = default);

    protected virtual void ConfigureHttpClient()
    {
        HttpClient.BaseAddress = new Uri(Options.BaseUrl);
        HttpClient.DefaultRequestHeaders.UserAgent.ParseAdd(Options.UserAgent);
        HttpClient.Timeout = TimeSpan.FromSeconds(Options.TimeoutSeconds);
    }

    protected async Task<TResponse> SendRequestAsync<TResponse>(
        HttpMethod method,
        string endpoint,
        object? requestBody = null,
        CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(method, endpoint);

        if (requestBody != null)
        {
            var json = JsonSerializer.Serialize(requestBody, JsonOptions);
            request.Content = new StringContent(json, Encoding.UTF8, "application/json");
        }

        Logger.LogDebug("Sending {Method} request to {Endpoint}", method, endpoint);

        try
        {
            using var response = await HttpClient.SendAsync(request, cancellationToken);
            var content = await response.Content.ReadAsStringAsync(cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                await HandleErrorResponseAsync(response, content);
            }

            Logger.LogDebug("Received successful response from {Endpoint}", endpoint);

            var result = JsonSerializer.Deserialize<TResponse>(content, JsonOptions);
            return result ?? throw new GitServiceException("Response deserialization resulted is null");
        }
        catch (HttpRequestException ex)
        {
            Logger.LogError(ex, "HTTP request failed for {Method} {Endpoint}", method, endpoint);
            throw new GitServiceException("Network error occurred while communicating with Git service", ex);
        }
        catch (TaskCanceledException ex) when (ex.InnerException is TimeoutException)
        {
            Logger.LogError(ex, "Request timeout for {Method} {Endpoint}", method, endpoint);
            throw new GitServiceException("Request timeout", ex);
        }
        catch (JsonException ex)
        {
            Logger.LogError(ex, "Failed to deserialize response from {Method} {Endpoint}", method, endpoint);
            throw new GitServiceException("Invalid response format from Git service", ex);
        }
    }

    protected virtual async Task HandleErrorResponseAsync(HttpResponseMessage response, string content)
    {
        var statusCode = response.StatusCode;
        var errorMessage = $"Git service returned {statusCode}";

        Logger.LogWarning("Git service error: {StatusCode} - {Content}", statusCode, content);

        switch (statusCode)
        {
            case HttpStatusCode.NotFound:
                throw new IssueNotFoundException("repository", "unknown");

            case HttpStatusCode.Unauthorized:
                throw new GitServiceException("Authentication failed. Please check your access token.");

            case HttpStatusCode.Forbidden:
                throw new GitServiceException("Access denied. You don't have permission to perform this action.");

            case HttpStatusCode.UnprocessableEntity:
                throw new GitServiceException("Invalid request data. Please check your input.");

            case HttpStatusCode.TooManyRequests:
                throw new GitServiceException("Rate limit exceeded. Please try again later.");

            default:
                throw new GitServiceException($"{errorMessage}: {content}");
        }
    }

    protected static string ValidateRepository(string repository)
    {
        if (string.IsNullOrWhiteSpace(repository))
            throw new ArgumentException("Repository cannot be null or empty", nameof(repository));

        if (!repository.Contains('/') || repository.Split('/').Length != 2)
            throw new InvalidRepositoryException(repository);

        return repository;
    }

    protected static string ValidateIssueId(string issueId)
    {
        if (string.IsNullOrWhiteSpace(issueId))
            throw new ArgumentException("Issue ID cannot be null or empty", nameof(issueId));

        return issueId;
    }
}
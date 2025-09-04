using GitIssueManager.Core.Application.DTOs;
using GitIssueManager.Core.Domain;
using GitIssueManager.Core.Domain.Enums;
using GitIssueManager.Core.Exceptions;
using GitIssueManager.Infrastructure.Adapters.Github.Models;
using GitIssueManager.Infrastructure.Common;
using GitIssueManager.Infrastructure.Configuration;
using Microsoft.Extensions.Logging;

namespace GitIssueManager.Infrastructure.Adapters.Github;

public class GitHubService : BaseGitService
{
    public override GitServiceType ServiceType => GitServiceType.GitHub;

    public GitHubService(HttpClient httpClient, GitServiceOptions options, ILogger<GitHubService> logger)
        : base(httpClient, options, logger)
    {
    }

    protected override void ConfigureHttpClient()
    {
        base.ConfigureHttpClient();
        HttpClient.SetAuthorizationHeader("Bearer", Options.Token);
        HttpClient.SetAcceptHeader("application/vnd.github+json");
        HttpClient.DefaultRequestHeaders.Add("X-GitHub-Api-Version", "2022-11-28");
    }

    public override async Task<Issue> CreateIssueAsync(
        string repository,
        CreateIssueRequest request,
        CancellationToken cancellationToken = default)
    {
        var validatedRepository = ValidateRepository(repository);
        ArgumentNullException.ThrowIfNull(request);

        Logger.LogInformation("Creating GitHub issue in repository: {Repository}", validatedRepository);

        var gitHubRequest = new GitHubCreateIssueRequest
        {
            Title = request.Title,
            Body = request.Description
        };

        try
        {
            var response = await SendRequestAsync<GitHubIssueResponse>(
                HttpMethod.Post,
                $"/repos/{validatedRepository}/issues",
                gitHubRequest,
                cancellationToken);

            return MapToIssue(response, validatedRepository);
        }
        catch (GitServiceException ex) when (ex.Message.Contains("404"))
        {
            throw new InvalidRepositoryException(validatedRepository);
        }
    }

    public override async Task<Issue> UpdateIssueAsync(
        string repository,
        string issueId,
        UpdateIssueRequest request,
        CancellationToken cancellationToken = default)
    {
        var validatedRepository = ValidateRepository(repository);
        var validatedIssueId = ValidateIssueId(issueId);
        ArgumentNullException.ThrowIfNull(request);

        if (string.IsNullOrWhiteSpace(request.Title) && string.IsNullOrWhiteSpace(request.Description))
        {
            throw new ArgumentException("At least one field (Title or Description) must be provided for update");
        }

        Logger.LogInformation("Updating GitHub issue {IssueId} in repository: {Repository}", validatedIssueId,
            validatedRepository);

        var gitHubRequest = new GitHubUpdateIssueRequest
        {
            Title = request.Title,
            Body = request.Description,
        };

        try
        {
            var response = await SendRequestAsync<GitHubIssueResponse>(
                HttpMethod.Patch,
                $"/repos/{validatedRepository}/issues/{validatedIssueId}",
                gitHubRequest,
                cancellationToken);

            return MapToIssue(response, validatedRepository);
        }
        catch (GitServiceException ex) when (ex.Message.Contains("404"))
        {
            throw new IssueNotFoundException(validatedRepository, validatedIssueId);
        }
    }

    public override async Task<Issue> CloseIssueAsync(
        string repository,
        string issueId,
        CancellationToken cancellationToken = default)
    {
        var validatedRepository = ValidateRepository(repository);
        var validatedIssueId = ValidateIssueId(issueId);

        Logger.LogInformation("Closing GitHub issue {IssueId} in repository: {Repository}", validatedIssueId,
            validatedRepository);
        try
        {
            var response = await SendRequestAsync<GitHubIssueResponse>(
                HttpMethod.Patch,
                $"/repos/{validatedRepository}/issues/{validatedIssueId}",
                new GitHubCloseIssueRequest(),
                cancellationToken);

            return MapToIssue(response, validatedRepository);
        }
        catch (GitServiceException ex) when (ex.Message.Contains("404"))
        {
            throw new IssueNotFoundException(validatedRepository, validatedIssueId);
        }
    }

    public override async Task<Issue> GetIssueAsync(
        string repository,
        string issueId,
        CancellationToken cancellationToken = default)
    {
        var validatedRepository = ValidateRepository(repository);
        var validatedIssueId = ValidateIssueId(issueId);

        Logger.LogDebug("Getting GitHub issue {IssueId} from repository: {Repository}", validatedIssueId,
            validatedRepository);

        try
        {
            var response = await SendRequestAsync<GitHubIssueResponse>(
                HttpMethod.Get,
                $"/repos/{validatedRepository}/issues/{validatedIssueId}",
                cancellationToken: cancellationToken);

            return MapToIssue(response, validatedRepository);
        }
        catch (GitServiceException ex) when (ex.Message.Contains("404"))
        {
            throw new IssueNotFoundException(validatedRepository, validatedIssueId);
        }
    }

    private static Issue MapToIssue(GitHubIssueResponse response, string repository)
    {
        var status = response.State.Equals("closed", StringComparison.OrdinalIgnoreCase)
            ? IssueStatus.Closed
            : IssueStatus.Open;

        return new Issue(
            id: response.Number.ToString(),
            title: response.Title,
            description: response.Body ?? string.Empty,
            status: status,
            gitService: GitServiceType.GitHub,
            repository: repository,
            createdAt: response.CreatedAt,
            updatedAt: response.UpdatedAt
        );
    }
}
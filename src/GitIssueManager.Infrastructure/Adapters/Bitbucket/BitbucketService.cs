using System.Text;
using GitIssueManager.Core.Application.DTOs;
using GitIssueManager.Core.Domain;
using GitIssueManager.Core.Domain.Enums;
using GitIssueManager.Core.Exceptions;
using GitIssueManager.Infrastructure.Adapters.Bitbucket.Models;
using GitIssueManager.Infrastructure.Common;
using GitIssueManager.Infrastructure.Configuration;
using Microsoft.Extensions.Logging;

namespace GitIssueManager.Infrastructure.Adapters.Bitbucket;

public sealed class BitbucketService : BaseGitService
{
    public override GitServiceType ServiceType => GitServiceType.Bitbucket;

    public BitbucketService(HttpClient httpClient, GitServiceOptions options, ILogger<BitbucketService> logger)
        : base(httpClient, options, logger)
    {
    }

    protected override void ConfigureHttpClient()
    {
        base.ConfigureHttpClient();
        var credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes(Options.Token));
        HttpClient.SetAuthorizationHeader("Basic", credentials);
        HttpClient.SetAcceptHeader("application/json");
    }

    public override async Task<Issue> CreateIssueAsync(
        string repository,
        CreateIssueRequest request,
        CancellationToken cancellationToken = default)
    {
        var validatedRepository = ValidateRepository(repository);
        ArgumentNullException.ThrowIfNull(request);

        Logger.LogInformation("Creating Bitbucket issue in repository: {Repository}", validatedRepository);

        var bitbucketRequest = new BitbucketCreateIssueRequest
        {
            Title = request.Title,
            Content = new BitbucketIssueContent
            {
                Raw = request.Description
            }
        };

        try
        {
            var response = await SendRequestAsync<BitbucketIssueResponse>(
                HttpMethod.Post,
                $"repositories/{validatedRepository}/issues",
                bitbucketRequest,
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

        Logger.LogInformation("Updating Bitbucket issue {IssueId} in repository: {Repository}", validatedIssueId,
            validatedRepository);

        var bitbucketRequest = new BitbucketUpdateIssueRequest
        {
            Title = request.Title,
            Content = !string.IsNullOrWhiteSpace(request.Description)
                ? new BitbucketIssueContent { Raw = request.Description }
                : null
        };

        try
        {
            var response = await SendRequestAsync<BitbucketIssueResponse>(
                HttpMethod.Put,
                $"repositories/{validatedRepository}/issues/{validatedIssueId}",
                bitbucketRequest,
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

        Logger.LogInformation("Closing Bitbucket issue {IssueId} in repository: {Repository}", validatedIssueId,
            validatedRepository);

        try
        {
            var response = await SendRequestAsync<BitbucketIssueResponse>(
                HttpMethod.Put,
                $"repositories/{validatedRepository}/issues/{validatedIssueId}",
                new BitbucketCloseIssueRequest(),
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

        Logger.LogDebug("Getting Bitbucket issue {IssueId} from repository: {Repository}", validatedIssueId,
            validatedRepository);

        try
        {
            var response = await SendRequestAsync<BitbucketIssueResponse>(
                HttpMethod.Get,
                $"repositories/{validatedRepository}/issues/{validatedIssueId}",
                cancellationToken: cancellationToken);

            return MapToIssue(response, validatedRepository);
        }
        catch (GitServiceException ex) when (ex.Message.Contains("404"))
        {
            throw new IssueNotFoundException(validatedRepository, validatedIssueId);
        }
    }

    private static Issue MapToIssue(BitbucketIssueResponse response, string repository)
    {
        // Bitbucket states: new, open, resolved, on hold, invalid, duplicate, wontfix, closed
        var status = IsClosedState(response.State)
            ? IssueStatus.Closed
            : IssueStatus.Open;

        return new Issue(
            id: response.Id.ToString(),
            title: response.Title,
            description: response.Content?.Raw ?? string.Empty,
            status: status,
            gitService: GitServiceType.Bitbucket,
            repository: repository,
            createdAt: response.CreatedOn,
            updatedAt: response.UpdatedOn
        );
    }

    private static bool IsClosedState(string state)
    {
        var closedStates = new[] { "resolved", "invalid", "duplicate", "wontfix", "closed" };
        return closedStates.Contains(state.ToLowerInvariant());
    }
}
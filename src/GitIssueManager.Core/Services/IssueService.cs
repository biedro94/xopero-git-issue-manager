using GitIssueManager.Core.Application.DTOs;
using GitIssueManager.Core.Domain;
using GitIssueManager.Core.Domain.Enums;
using GitIssueManager.Core.Exceptions;
using GitIssueManager.Core.Ports;
using Microsoft.Extensions.Logging;

namespace GitIssueManager.Core.Services;

public sealed class IssueService : IIssueService
{
    private readonly IGitServiceFactory _gitServiceFactory;
    private readonly ILogger<IssueService> _logger;

    public IssueService(IGitServiceFactory gitServiceFactory, ILogger<IssueService> logger)
    {
        _gitServiceFactory = gitServiceFactory ?? throw new ArgumentNullException(nameof(gitServiceFactory));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<IssueResponse> CreateIssueAsync(
        GitServiceType serviceType, 
        string repository, 
        CreateIssueRequest request, 
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (string.IsNullOrWhiteSpace(repository))
            throw new ArgumentException("Repository cannot be null or empty", nameof(repository));

        _logger.LogInformation("Creating issue in {ServiceType} repository: {Repository}", serviceType, repository);

        try
        {
            var gitService = _gitServiceFactory.CreateService(serviceType);
            var issue = await gitService.CreateIssueAsync(repository, request, cancellationToken);
            
            _logger.LogInformation("Successfully created issue {IssueId} in {Repository}", issue.Id, repository);
            
            return MapToResponse(issue);
        }
        catch (Exception ex) when (ex is not GitIssueManagerException)
        {
            _logger.LogError(ex, "Failed to create issue in {Repository}", repository);
            throw new GitServiceException("Failed to create issue", ex);
        }
    }

    public async Task<IssueResponse> UpdateIssueAsync(
        GitServiceType serviceType, 
        string repository, 
        string issueId, 
        UpdateIssueRequest request, 
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (string.IsNullOrWhiteSpace(repository))
            throw new ArgumentException("Repository cannot be null or empty", nameof(repository));
        if (string.IsNullOrWhiteSpace(issueId))
            throw new ArgumentException("Issue ID cannot be null or empty", nameof(issueId));

        _logger.LogInformation("Updating issue {IssueId} in {ServiceType} repository: {Repository}", issueId, serviceType, repository);

        try
        {
            var gitService = _gitServiceFactory.CreateService(serviceType);
            var issue = await gitService.UpdateIssueAsync(repository, issueId, request, cancellationToken);
            
            _logger.LogInformation("Successfully updated issue {IssueId} in {Repository}", issueId, repository);
            
            return MapToResponse(issue);
        }
        catch (Exception ex) when (ex is not GitIssueManagerException)
        {
            _logger.LogError(ex, "Failed to update issue {IssueId} in {Repository}", issueId, repository);
            throw new GitServiceException("Failed to update issue", ex);
        }
    }

    public async Task<IssueResponse> CloseIssueAsync(
        GitServiceType serviceType, 
        string repository, 
        string issueId, 
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(repository))
            throw new ArgumentException("Repository cannot be null or empty", nameof(repository));
        if (string.IsNullOrWhiteSpace(issueId))
            throw new ArgumentException("Issue ID cannot be null or empty", nameof(issueId));

        _logger.LogInformation("Closing issue {IssueId} in {ServiceType} repository: {Repository}", issueId, serviceType, repository);

        try
        {
            var gitService = _gitServiceFactory.CreateService(serviceType);
            var issue = await gitService.CloseIssueAsync(repository, issueId, cancellationToken);
            
            _logger.LogInformation("Successfully closed issue {IssueId} in {Repository}", issueId, repository);
            
            return MapToResponse(issue);
        }
        catch (Exception ex) when (ex is not GitIssueManagerException)
        {
            _logger.LogError(ex, "Failed to close issue {IssueId} in {Repository}", issueId, repository);
            throw new GitServiceException("Failed to close issue", ex);
        }
    }

    public async Task<IssueResponse> GetIssueAsync(
        GitServiceType serviceType, 
        string repository, 
        string issueId, 
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(repository))
            throw new ArgumentException("Repository cannot be null or empty", nameof(repository));
        if (string.IsNullOrWhiteSpace(issueId))
            throw new ArgumentException("Issue ID cannot be null or empty", nameof(issueId));

        _logger.LogDebug("Getting issue {IssueId} from {ServiceType} repository: {Repository}", issueId, serviceType, repository);

        try
        {
            var gitService = _gitServiceFactory.CreateService(serviceType);
            var issue = await gitService.GetIssueAsync(repository, issueId, cancellationToken);
            
            return MapToResponse(issue);
        }
        catch (Exception ex) when (ex is not GitIssueManagerException)
        {
            _logger.LogError(ex, "Failed to get issue {IssueId} from {Repository}", issueId, repository);
            throw new GitServiceException("Failed to get issue", ex);
        }
    }

    private static IssueResponse MapToResponse(Issue issue)
    {
        return new IssueResponse
        {
            Id = issue.Id,
            Title = issue.Title,
            Description = issue.Description,
            Status = issue.Status,
            GitService = issue.GitService,
            Repository = issue.Repository,
            CreatedAt = issue.CreatedAt,
            UpdatedAt = issue.UpdatedAt
        };
    }
}
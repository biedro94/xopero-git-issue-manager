using GitIssueManager.Core.Application.DTOs;
using GitIssueManager.Core.Domain;
using GitIssueManager.Core.Domain.Enums;

namespace GitIssueManager.Core.Ports;

public interface IGitServiceRepository
{
    GitServiceType ServiceType { get; }
    Task<Issue> CreateIssueAsync(string repository, CreateIssueRequest request, CancellationToken cancellationToken = default);
    Task<Issue> UpdateIssueAsync(string repository, string issueId, UpdateIssueRequest request, CancellationToken cancellationToken = default);
    Task<Issue> CloseIssueAsync(string repository, string issueId, CancellationToken cancellationToken = default);
    Task<Issue> GetIssueAsync(string repository, string issueId, CancellationToken cancellationToken = default);
}
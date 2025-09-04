using GitIssueManager.Core.Application.DTOs;
using GitIssueManager.Core.Domain.Enums;

namespace GitIssueManager.Core.Ports;

public interface IIssueService
{
    Task<IssueResponse> CreateIssueAsync(GitServiceType serviceType, string repository, CreateIssueRequest request, CancellationToken cancellationToken = default);
    Task<IssueResponse> UpdateIssueAsync(GitServiceType serviceType, string repository, string issueId, UpdateIssueRequest request, CancellationToken cancellationToken = default);
    Task<IssueResponse> CloseIssueAsync(GitServiceType serviceType, string repository, string issueId, CancellationToken cancellationToken = default);
    Task<IssueResponse> GetIssueAsync(GitServiceType serviceType, string repository, string issueId, CancellationToken cancellationToken = default);
}
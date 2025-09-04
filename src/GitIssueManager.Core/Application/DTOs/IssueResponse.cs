using GitIssueManager.Core.Domain.Enums;

namespace GitIssueManager.Core.Application.DTOs;

public record IssueResponse
{
    public required string Id { get; init; }
    public required string Title { get; init; }
    public required string Description { get; init; }
    public required IssueStatus Status { get; init; }
    public required GitServiceType GitService { get; init; }
    public required string Repository { get; init; }
    public required DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }
}
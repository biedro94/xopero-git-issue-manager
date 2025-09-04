using GitIssueManager.Core.Domain.Enums;

namespace GitIssueManager.Core.Domain;

public class Issue
{
    public Issue(
        string id, 
        string title, 
        string description, 
        IssueStatus status, 
        GitServiceType gitService, 
        string repository,
        DateTime createdAt,
        DateTime? updatedAt = null)
    {
        Id = id ?? throw new ArgumentNullException(nameof(id));
        Title = title ?? throw new ArgumentNullException(nameof(title));
        Description = description ?? throw new ArgumentNullException(nameof(description));
        Status = status;
        GitService = gitService;
        Repository = repository ?? throw new ArgumentNullException(nameof(repository));
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
    }

    public string Id { get; private set; }
    public string Title { get; private set; }
    public string Description { get; private set; }
    public IssueStatus Status { get; private set; }
    public GitServiceType GitService { get; private set; }
    public string Repository { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
}
namespace GitIssueManager.Core.Exceptions;

public class IssueNotFoundException : GitIssueManagerException
{
    public IssueNotFoundException(string repository, string issueId) 
        : base($"Issue with ID '{issueId}' not found in repository '{repository}'") { }
}
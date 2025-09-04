namespace GitIssueManager.Core.Exceptions;

public class GitServiceException : GitIssueManagerException
{
    public GitServiceException(string message) : base(message) { }
    public GitServiceException(string message, Exception innerException) : base(message, innerException) { }
}
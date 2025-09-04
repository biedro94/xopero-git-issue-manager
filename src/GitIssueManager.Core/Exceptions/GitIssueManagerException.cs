namespace GitIssueManager.Core.Exceptions;

public class GitIssueManagerException : Exception
{
    protected GitIssueManagerException(string message) : base(message) { }
    protected GitIssueManagerException(string message, Exception innerException) : base(message, innerException) { }
}
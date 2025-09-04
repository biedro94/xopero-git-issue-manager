namespace GitIssueManager.Core.Exceptions;

public class InvalidRepositoryException : GitIssueManagerException
{
    public InvalidRepositoryException(string repository) 
        : base($"Repository '{repository}' is invalid or does not exist") { }
}
using GitIssueManager.Core.Domain.Enums;

namespace GitIssueManager.Core.Ports;
public interface IGitServiceFactory
{
    IGitServiceRepository CreateService(GitServiceType serviceType);
    IReadOnlyCollection<GitServiceType> GetSupportedServices();
}
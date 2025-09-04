using System.Text.Json.Serialization;

namespace GitIssueManager.Infrastructure.Adapters.Bitbucket.Models;

internal record BitbucketRepositoryInfo
{
    [JsonPropertyName("full_name")]
    public required string FullName { get; init; }
}
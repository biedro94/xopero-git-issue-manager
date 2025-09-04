using System.Text.Json.Serialization;

namespace GitIssueManager.Infrastructure.Adapters.Github.Models;

internal record GitHubRepositoryInfo
{
    [JsonPropertyName("full_name")]
    public required string FullName { get; init; }
}
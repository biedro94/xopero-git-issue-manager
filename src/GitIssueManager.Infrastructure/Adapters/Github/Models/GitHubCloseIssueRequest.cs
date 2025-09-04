using System.Text.Json.Serialization;

namespace GitIssueManager.Infrastructure.Adapters.Github.Models;

internal record GitHubCloseIssueRequest
{
    [JsonPropertyName("state")]
    public string State { get; init; } = "closed";
}
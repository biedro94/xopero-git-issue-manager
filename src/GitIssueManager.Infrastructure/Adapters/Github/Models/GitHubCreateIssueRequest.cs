using System.Text.Json.Serialization;

namespace GitIssueManager.Infrastructure.Adapters.Github.Models;

internal record GitHubCreateIssueRequest
{
    [JsonPropertyName("title")]
    public required string Title { get; init; }

    [JsonPropertyName("body")]
    public required string Body { get; init; }
}
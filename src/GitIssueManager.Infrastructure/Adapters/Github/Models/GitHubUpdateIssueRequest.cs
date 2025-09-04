using System.Text.Json.Serialization;

namespace GitIssueManager.Infrastructure.Adapters.Github.Models;

internal record GitHubUpdateIssueRequest
{
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    [JsonPropertyName("body")]
    public string? Body { get; init; }
}
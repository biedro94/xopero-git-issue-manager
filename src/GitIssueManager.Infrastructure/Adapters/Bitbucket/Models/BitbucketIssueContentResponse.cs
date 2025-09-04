using System.Text.Json.Serialization;

namespace GitIssueManager.Infrastructure.Adapters.Bitbucket.Models;

internal record BitbucketIssueContentResponse
{
    [JsonPropertyName("raw")]
    public string? Raw { get; init; }
}
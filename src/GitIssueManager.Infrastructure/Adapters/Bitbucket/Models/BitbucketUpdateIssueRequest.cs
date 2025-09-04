using System.Text.Json.Serialization;

namespace GitIssueManager.Infrastructure.Adapters.Bitbucket.Models;

internal record BitbucketUpdateIssueRequest
{
    [JsonPropertyName("title")] public string? Title { get; init; }

    [JsonPropertyName("content")] public BitbucketIssueContent? Content { get; init; }
}
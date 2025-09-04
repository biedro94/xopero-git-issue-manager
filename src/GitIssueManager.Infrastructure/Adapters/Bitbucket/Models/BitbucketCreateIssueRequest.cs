using System.Text.Json.Serialization;

namespace GitIssueManager.Infrastructure.Adapters.Bitbucket.Models;

internal record BitbucketCreateIssueRequest
{
    [JsonPropertyName("title")]
    public required string Title { get; init; }

    [JsonPropertyName("content")]
    public BitbucketIssueContent? Content { get; init; }
}
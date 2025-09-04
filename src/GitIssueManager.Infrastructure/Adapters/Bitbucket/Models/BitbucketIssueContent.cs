using System.Text.Json.Serialization;

namespace GitIssueManager.Infrastructure.Adapters.Bitbucket.Models;

internal record BitbucketIssueContent
{
    [JsonPropertyName("raw")]
    public required string Raw { get; init; }
}
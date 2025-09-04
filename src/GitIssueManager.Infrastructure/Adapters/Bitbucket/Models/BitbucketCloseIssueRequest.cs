using System.Text.Json.Serialization;

namespace GitIssueManager.Infrastructure.Adapters.Bitbucket.Models;

public class BitbucketCloseIssueRequest
{
    [JsonPropertyName("state")] public string? State { get; init; } = "closed";
}
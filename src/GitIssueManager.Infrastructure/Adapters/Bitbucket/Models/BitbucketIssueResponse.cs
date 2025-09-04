using System.Text.Json.Serialization;

namespace GitIssueManager.Infrastructure.Adapters.Bitbucket.Models;

internal record BitbucketIssueResponse
{
    [JsonPropertyName("id")]
    public int Id { get; init; }

    [JsonPropertyName("title")]
    public required string Title { get; init; }

    [JsonPropertyName("content")]
    public BitbucketIssueContentResponse? Content { get; init; }

    [JsonPropertyName("state")]
    public required string State { get; init; }

    [JsonPropertyName("created_on")]
    public DateTime CreatedOn { get; init; }

    [JsonPropertyName("updated_on")]
    public DateTime? UpdatedOn { get; init; }

    [JsonPropertyName("repository")]
    public BitbucketRepositoryInfo? Repository { get; init; }
}

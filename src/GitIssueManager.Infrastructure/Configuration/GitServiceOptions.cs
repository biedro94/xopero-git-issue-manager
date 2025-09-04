using System.ComponentModel.DataAnnotations;

namespace GitIssueManager.Infrastructure.Configuration;

public class GitServiceOptions
{
    [Required(ErrorMessage = "BaseUrl is required")]
    [Url(ErrorMessage = "BaseUrl must be a valid URL")]
    public required string BaseUrl { get; init; }

    [Required(ErrorMessage = "Token is required")]
    [MinLength(1, ErrorMessage = "Token cannot be empty")]
    public required string Token { get; init; }

    public string? UserAgent { get; init; } = "GitIssueManager/1.0";

    public int TimeoutSeconds { get; init; } = 30;
}
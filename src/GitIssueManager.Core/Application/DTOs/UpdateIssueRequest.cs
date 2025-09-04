using System.ComponentModel.DataAnnotations;

namespace GitIssueManager.Core.Application.DTOs;

public record UpdateIssueRequest
{
    [StringLength(255, MinimumLength = 1, ErrorMessage = "Title must be between 1 and 255 characters")]
    public string? Title { get; init; }

    [StringLength(65000, MinimumLength = 1, ErrorMessage = "Description must be between 1 and 65000 characters")]
    public string? Description { get; init; }
}
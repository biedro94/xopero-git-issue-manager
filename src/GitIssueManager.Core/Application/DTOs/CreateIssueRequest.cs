using System.ComponentModel.DataAnnotations;

namespace GitIssueManager.Core.Application.DTOs;

public record CreateIssueRequest
{
    [Required(ErrorMessage = "Title is required")]
    [StringLength(255, MinimumLength = 1, ErrorMessage = "Title must be between 1 and 255 characters")]
    public required string Title { get; init; }

    [Required(ErrorMessage = "Description is required")]
    [StringLength(65000, MinimumLength = 1, ErrorMessage = "Description must be between 1 and 65000 characters")]
    public required string Description { get; init; }
}
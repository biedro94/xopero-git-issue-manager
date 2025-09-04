using GitIssueManager.Core.Application.DTOs;
using GitIssueManager.Core.Domain.Enums;
using GitIssueManager.Core.Exceptions;
using GitIssueManager.Core.Ports;
using Microsoft.AspNetCore.Mvc;

namespace GitIssueManager.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public sealed class IssuesController : ControllerBase
{
    private readonly IIssueService _issueService;
    private readonly ILogger<IssuesController> _logger;

    public IssuesController(IIssueService issueService, ILogger<IssuesController> logger)
    {
        _issueService = issueService ?? throw new ArgumentNullException(nameof(issueService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Creates a new issue in the specified repository
    /// </summary>
    /// <param name="serviceType">Git service type (GitHub, Bitbucket)</param>
    /// <param name="owner">Owner repository</param>
    /// <param name="repo">Repository name</param>
    /// <param name="request">Issue creation request</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Created issue</returns>
    [HttpPost("{serviceType}/{owner}/{repo}")]
    [ProducesResponseType(typeof(IssueResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IssueResponse>> CreateIssueAsync(
        [FromRoute] GitServiceType serviceType,
        [FromRoute] string owner,
        [FromRoute] string repo,
        [FromBody] CreateIssueRequest request,
        CancellationToken cancellationToken = default)
    {
        var repository = $"{owner}/{repo}";
        try
        {
            _logger.LogInformation("Creating issue in {ServiceType} repository: {Repository}", serviceType, repository);

            var issue = await _issueService.CreateIssueAsync(serviceType, repository, request, cancellationToken);

            return Ok(issue);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Invalid argument for creating issue");
            return BadRequest(CreateProblemDetails("Invalid input", ex.Message, StatusCodes.Status400BadRequest));
        }
        catch (InvalidRepositoryException ex)
        {
            _logger.LogWarning(ex, "Invalid repository: {Repository}", repository);
            return NotFound(CreateProblemDetails("Repository not found", ex.Message, StatusCodes.Status404NotFound));
        }
        catch (GitServiceException ex)
        {
            _logger.LogError(ex, "Git service error while creating issue");
            return StatusCode(StatusCodes.Status500InternalServerError,
                CreateProblemDetails("Git service error", ex.Message, StatusCodes.Status500InternalServerError));
        }
    }
    
    /// <summary>
    /// Updates an existing issue
    /// </summary>
    /// <param name="serviceType">Git service type (GitHub, Bitbucket)</param>
    /// <param name="owner">Owner repository</param>
    /// <param name="repo">Repository name</param>
    /// <param name="issueId">Issue identifier</param>
    /// <param name="request">Issue update request</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Updated issue</returns>
    [HttpPut("{serviceType}/{owner}/{repo}/{issueId}")]
    [ProducesResponseType(typeof(IssueResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IssueResponse>> UpdateIssueAsync(
        [FromRoute] GitServiceType serviceType,
        [FromRoute] string owner,
        [FromRoute] string repo,
        [FromRoute] string issueId,
        [FromBody] UpdateIssueRequest request,
        CancellationToken cancellationToken = default)
    {
        var repository = $"{owner}/{repo}";
        try
        {
            _logger.LogInformation("Updating issue {IssueId} in {ServiceType} repository: {Repository}", issueId,
                serviceType, repository);

            var issue = await _issueService.UpdateIssueAsync(serviceType, repository, issueId, request,
                cancellationToken);

            return Ok(issue);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Invalid argument for updating issue");
            return BadRequest(CreateProblemDetails("Invalid input", ex.Message, StatusCodes.Status400BadRequest));
        }
        catch (IssueNotFoundException ex)
        {
            _logger.LogWarning(ex, "Issue not found: {IssueId}", issueId);
            return NotFound(CreateProblemDetails("Issue not found", ex.Message, StatusCodes.Status404NotFound));
        }
        catch (GitServiceException ex)
        {
            _logger.LogError(ex, "Git service error while updating issue");
            return StatusCode(StatusCodes.Status500InternalServerError,
                CreateProblemDetails("Git service error", ex.Message, StatusCodes.Status500InternalServerError));
        }
    }

    /// <summary>
    /// Closes an existing issue
    /// </summary>
    /// <param name="serviceType">Git service type (GitHub, Bitbucket)</param>
    /// <param name="owner">Owner repository</param>
    /// <param name="repo">Repository name</param>
    /// <param name="issueId">Issue identifier</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Closed issue</returns>
    [HttpPatch("{serviceType}/{owner}/{repo}/{issueId}/close")]
    [ProducesResponseType(typeof(IssueResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IssueResponse>> CloseIssueAsync(
        [FromRoute] GitServiceType serviceType,
        [FromRoute] string owner,
        [FromRoute] string repo,
        [FromRoute] string issueId,
        CancellationToken cancellationToken = default)
    {
        var repository = $"{owner}/{repo}";
        try
        {
            _logger.LogInformation("Closing issue {IssueId} in {ServiceType} repository: {Repository}", issueId,
                serviceType, repository);

            var issue = await _issueService.CloseIssueAsync(serviceType, repository, issueId, cancellationToken);

            return Ok(issue);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Invalid argument for closing issue");
            return BadRequest(CreateProblemDetails("Invalid input", ex.Message, StatusCodes.Status400BadRequest));
        }
        catch (IssueNotFoundException ex)
        {
            _logger.LogWarning(ex, "Issue not found: {IssueId}", issueId);
            return NotFound(CreateProblemDetails("Issue not found", ex.Message, StatusCodes.Status404NotFound));
        }
        catch (GitServiceException ex)
        {
            _logger.LogError(ex, "Git service error while closing issue");
            return StatusCode(StatusCodes.Status500InternalServerError,
                CreateProblemDetails("Git service error", ex.Message, StatusCodes.Status500InternalServerError));
        }
    }

    /// <summary>
    /// Gets an existing issue
    /// </summary>
    /// <param name="serviceType">Git service type (GitHub, Bitbucket)</param>
    /// <param name="owner">Owner repository</param>
    /// <param name="repo">Repository name</param>
    /// <param name="issueId">Issue identifier</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Issue details</returns>
    [HttpGet("{serviceType}/{owner}/{repo}/{issueId}")]
    [ProducesResponseType(typeof(IssueResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IssueResponse>> GetIssueAsync(
        [FromRoute] GitServiceType serviceType,
        [FromRoute] string owner,
        [FromRoute] string repo,
        [FromRoute] string issueId,
        CancellationToken cancellationToken = default)
    {
        var repository = $"{owner}/{repo}";
        try
        {
            _logger.LogDebug("Getting issue {IssueId} from {ServiceType} repository: {Repository}", issueId,
                serviceType, repository);

            var issue = await _issueService.GetIssueAsync(serviceType, repository, issueId, cancellationToken);

            return Ok(issue);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Invalid argument for getting issue");
            return BadRequest(CreateProblemDetails("Invalid input", ex.Message, StatusCodes.Status400BadRequest));
        }
        catch (IssueNotFoundException ex)
        {
            _logger.LogWarning(ex, "Issue not found: {IssueId}", issueId);
            return NotFound(CreateProblemDetails("Issue not found", ex.Message, StatusCodes.Status404NotFound));
        }
        catch (GitServiceException ex)
        {
            _logger.LogError(ex, "Git service error while getting issue");
            return StatusCode(StatusCodes.Status500InternalServerError,
                CreateProblemDetails("Git service error", ex.Message, StatusCodes.Status500InternalServerError));
        }
    }

    /// <summary>
    /// Gets supported Git service types
    /// </summary>
    /// <returns>List of supported service types</returns>
    [HttpGet("supported-services")]
    [ProducesResponseType(typeof(GitServiceType[]), StatusCodes.Status200OK)]
    public ActionResult<GitServiceType[]> GetSupportedServices()
    {
        return Ok(Enum.GetValues<GitServiceType>());
    }

    private static ProblemDetails CreateProblemDetails(string title, string detail, int statusCode)
    {
        return new ProblemDetails
        {
            Title = title,
            Detail = detail,
            Status = statusCode,
            Type = "https://tools.ietf.org/html/rfc7231"
        };
    }
}
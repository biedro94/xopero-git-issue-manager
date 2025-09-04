using System.Net;
using System.Text.Json;
using GitIssueManager.Core.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace GitIssueManager.Api.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An unhandled exception occurred");
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var problemDetails = exception switch
        {
            ArgumentException argEx => CreateProblemDetails(
                "Invalid Argument",
                argEx.Message,
                (int)HttpStatusCode.BadRequest),

            IssueNotFoundException notFoundEx => CreateProblemDetails(
                "Resource Not Found",
                notFoundEx.Message,
                (int)HttpStatusCode.NotFound),

            InvalidRepositoryException repoEx => CreateProblemDetails(
                "Invalid Repository",
                repoEx.Message,
                (int)HttpStatusCode.NotFound),

            GitServiceException gitEx => CreateProblemDetails(
                "Git Service Error",
                gitEx.Message,
                (int)HttpStatusCode.BadGateway),

            _ => CreateProblemDetails(
                "Internal Server Error",
                "An unexpected error occurred",
                (int)HttpStatusCode.InternalServerError)
        };

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = problemDetails.Status ?? (int)HttpStatusCode.InternalServerError;

        var jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        var json = JsonSerializer.Serialize(problemDetails, jsonOptions);
        await context.Response.WriteAsync(json);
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
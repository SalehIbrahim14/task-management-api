using System.Net;
using System.Text.Json;
using TaskManagement.Application.Common.Exceptions;
using TaskManagement.Application.Common.Models;
using TaskManagement.Domain.Exceptions;
using ValidationException = TaskManagement.Application.Common.Exceptions.ValidationException;

namespace TaskManagement.API.Middleware;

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
            _logger.LogError(ex, "Unhandled exception: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        var (statusCode, response) = exception switch
        {
            NotFoundException ex => (HttpStatusCode.NotFound,
                ApiResponse<object>.Fail(ex.Message)),
            ValidationException ex => (HttpStatusCode.BadRequest,
                ApiResponse<object>.Fail("Validation failed.", ex.Errors)),
            DomainException ex => (HttpStatusCode.BadRequest,
                ApiResponse<object>.Fail("Validation failed.", [ex.Message])),
            ConflictException ex => (HttpStatusCode.Conflict,
                ApiResponse<object>.Fail(ex.Message)),
            UnauthorizedAccessException => (HttpStatusCode.Unauthorized,
                ApiResponse<object>.Fail("Unauthorized.")),
            _ => (HttpStatusCode.InternalServerError,
                ApiResponse<object>.Fail("An unexpected error occurred."))
        };

        context.Response.StatusCode = (int)statusCode;
        var json = JsonSerializer.Serialize(response, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
        await context.Response.WriteAsync(json);
    }
}

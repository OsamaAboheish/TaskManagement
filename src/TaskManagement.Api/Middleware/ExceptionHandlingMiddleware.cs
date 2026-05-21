using System.Net;
using FluentValidation;
using TaskManagement.Api.Helpers;
using TaskManagement.Application.DTOs.Common;
using TaskManagement.Application.Exceptions;

namespace TaskManagement.Api.Middleware;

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
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, response) = exception switch
        {
            ValidationException validationEx => (
                HttpStatusCode.BadRequest,
                new ErrorResponse
                {
                    Success = false,
                    Message = "Validation failed.",
                    Errors = validationEx.Errors
                        .GroupBy(e => e.PropertyName)
                        .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray())
                }),
            NotFoundException notFoundEx => (
                HttpStatusCode.NotFound,
                new ErrorResponse { Success = false, Message = notFoundEx.Message }),
            UnauthorizedException unauthorizedEx => (
                HttpStatusCode.Unauthorized,
                new ErrorResponse { Success = false, Message = unauthorizedEx.Message }),
            ForbiddenException forbiddenEx => (
                HttpStatusCode.Forbidden,
                new ErrorResponse { Success = false, Message = forbiddenEx.Message }),
            ConflictException conflictEx => (
                HttpStatusCode.Conflict,
                new ErrorResponse { Success = false, Message = conflictEx.Message }),
            BadRequestException badRequestEx => (
                HttpStatusCode.BadRequest,
                new ErrorResponse { Success = false, Message = badRequestEx.Message }),
            _ => (
                HttpStatusCode.InternalServerError,
                new ErrorResponse { Success = false, Message = "An unexpected error occurred." })
        };

        if (statusCode == HttpStatusCode.InternalServerError)
        {
            _logger.LogError(exception, "Unhandled exception occurred.");
        }

        await ErrorResponseWriter.WriteAsync(context.Response, (int)statusCode, response.Message, response.Errors);
    }
}

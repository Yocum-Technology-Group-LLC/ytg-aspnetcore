using Csla;
using Csla.Security;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Text;
using System.Text.Json;
using Ytg.Framework.Exceptions;

namespace Ytg.AspNetCore.Middleware;

public class YtgExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IWebHostEnvironment _webHostEnvironment;
    private readonly ILogger<YtgExceptionHandlingMiddleware> _logger;

    public YtgExceptionHandlingMiddleware(ILogger<YtgExceptionHandlingMiddleware> logger,
        RequestDelegate next,
        IWebHostEnvironment webHostEnvironment)
    {
        _next = next;
        _webHostEnvironment = webHostEnvironment;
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
            var code = HttpStatusCode.InternalServerError;
            var isPlainText = false;
            string? message = null;

            var dataPortalEx = ex as DataPortalException;
            var businessEx = dataPortalEx?.BusinessException;

            if (ex is FactoryInvalidCriteriaException)
            {
                code = HttpStatusCode.BadRequest;
                message = ex.Message;

                _logger.LogTrace(ex,
                    "Code: {code} - The model passed by the caller didn't pass factory validation(s). Message: {message}",
                    code,
                    message);
            }
            else if (ex is DatabaseValidationException || businessEx is DatabaseValidationException)
            {
                code = HttpStatusCode.BadRequest;
                message = businessEx?.Message ?? ex.Message;

                _logger.LogTrace(ex,
                    "Code: {code} - The model passed by the caller didn't pass database validation(s). Message: {message}",
                    code,
                    message);
            }
            else if (ex is DatabaseOperationException || businessEx is DatabaseOperationException)
            {
                isPlainText = true;
                code = HttpStatusCode.InternalServerError;
                message = businessEx?.Message ?? ex.Message;

                _logger.LogError(ex,
                   "Code: {code} - Database Operation Exception occurred. Message: {message}",
                   code,
                   message);
            }
            else if (ex is ObjectExistsException || businessEx is ObjectExistsException)
            {
                code = HttpStatusCode.Conflict;
                message = businessEx?.Message ?? ex.Message;

                _logger.LogTrace(ex,
                    "Code: {code} - The caller tried to create a duplicate item. Message: {message}",
                    code,
                    message);
            }
            else if (ex is DataNotFoundException || businessEx is DataNotFoundException)
            {
                code = HttpStatusCode.NotFound;
                var logMessage = businessEx?.Message ?? ex.Message;

                _logger.LogTrace(ex,
                    "Code: {code} - The caller tried to retrieve a resource that doesn't exist in our datastores. Message: {logMessage}",
                    code,
                    logMessage);
            }
            else if (ex is SecurityException || businessEx is SecurityException)
            {
                code = HttpStatusCode.Forbidden;
                message = businessEx?.Message ?? ex.Message;

                _logger.LogError(ex,
                   "Code: {code} - Database Operation Security Exception occurred. Message: {message}",
                   code,
                   message);
            }
            else if (businessEx is YtgDatabaseException)
            {
                if (_webHostEnvironment.IsDevelopment())
                {
                    isPlainText = true;
                    message = GetDatabaseErrors(ex.ToString(), businessEx);
                }

                _logger.LogError(ex,
                   "Code: {code} - Database  Exception occurred. Message: {message}",
                   code,
                   message);
            }
            else
            {
                if (_webHostEnvironment.IsDevelopment())
                {
                    isPlainText = true;
                    message = $"""
                        APPLICATION EXCEPTION:

                        {ex}
                        """;
                }

                _logger.LogError(ex,
                   "Code: {code} - Application  Exception occurred. Message: {message}",
                   code,
                   message);
            }

            context.Response.ContentType = isPlainText
                ? "text/plain"
                : "application/json";
            context.Response.StatusCode = (int)code;

            if (message is null)
            {
                return;
            }

            if (!isPlainText)
            {
                message = JsonSerializer.Serialize(message);
            }

            await context.Response.WriteAsync(message);
        }
    }

    private static string GetDatabaseErrors(string exceptionMessage, Exception businessException)
    {
        var sb = new StringBuilder();
        sb.AppendLine("DATABASE EXCEPTION:");
        sb.AppendLine();

        if (businessException is YtgDatabaseException ytgDatabaseEx)
        {
            sb.AppendLine("Error messages: ");
            foreach (var error in ytgDatabaseEx.Errors)
            {
                sb.AppendLine(error);
            }
        }

        sb.AppendLine();
        sb.AppendLine();
        sb.AppendLine(exceptionMessage);

        return sb.ToString();
    }
}

public static class YtgExceptionHandlingMiddlewareExtensions
{
    public static IApplicationBuilder UseYtgExceptionHandling(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<YtgExceptionHandlingMiddleware>();
    }
}

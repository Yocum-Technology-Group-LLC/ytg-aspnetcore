using Csla;
using Csla.Core;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using System.Net;
using Ytg.AspNetCore.Models;
using Ytg.Framework.Csla;

namespace Ytg.AspNetCore.Controllers;

public class YtgControllerBase : Controller
{
    protected readonly IWebHostEnvironment _webHostEnvironment;

    public const int DefaultPageNumber = 1;
    public const int DefaultPageSize = 25;

    public YtgControllerBase(IWebHostEnvironment webHostEnvironment)
    {
        this._webHostEnvironment = webHostEnvironment;
    }

    private static readonly ErrorMessage DefaultErrorMessage = new()
    {
        Field = "Exception",
        Errors = ["An error has occured"]
    };

    /// <summary>
    /// Returns an OK with an empty body.
    /// </summary>
    [ApiExplorerSettings(IgnoreApi = true)]
    public IActionResult WrappedEmptyOk()
    {
        return WrappedOk<object>(null);
    }

    /// <summary>
    /// Returns a result with the result as the body and a success flag
    /// </summary>
    [ApiExplorerSettings(IgnoreApi = true)]
    public IActionResult WrappedOk<T>(T? result)
    {
        return Ok(new WrappedResult
        {
            Success = true,
            Body = result,
        });
    }

    /// <summary>
    /// Returns a result with the result as the body and a success flag
    /// </summary>
    [ApiExplorerSettings(IgnoreApi = true)]
    public IActionResult WrappedInputError()
    {
        return StatusCode((int)HttpStatusCode.BadRequest, new WrappedResult
        {
            Success = false,
            ModelErrors = ModelState.Select(m => new ErrorMessage
            {
                Field = m.Key,
                Errors = m.Value?.Errors?.Select(e => e.ErrorMessage)
                         ?? [],
            }),
        });
    }

    /// <summary>
    /// Returns a result with the result as the body and a success flag
    /// </summary>
    /// <param name="fieldName">If set to non null the ModelErrors property will be set. If null errors will go on the Errors property</param>
    [ApiExplorerSettings(IgnoreApi = true)]
    public IActionResult WrappedError(string error, string? fieldName = null)
    {
        ErrorMessage[] errorMessage =
        [
            new()
            {
                Field = fieldName ?? "Error",
                Errors = [error],
            },
        ];

        return StatusCode((int)HttpStatusCode.InternalServerError, new WrappedResult
        {
            Success = false,
            Errors = fieldName is null ? errorMessage : null,
            ModelErrors = fieldName is not null ? errorMessage : null
        });
    }

    /// <summary>
    /// Returns a result with the result as the body and a success flag
    /// <paramref name="includeStack">
    ///		Whether to include the exception stack trace.
    ///		If omitted, stack trace will only be returned if running in development environment.
    ///	</paramref>
    /// </summary>
    [ApiExplorerSettings(IgnoreApi = true)]
    public IActionResult WrappedException(Exception e, bool? includeStack = null)
    {
        var result = GetExceptionWrappedResult(e, _webHostEnvironment, includeStack);
        return StatusCode((int)HttpStatusCode.InternalServerError, result);
    }

    private async Task<IActionResult?> SaveAsyncInternal(IBusinessBase businessObject)
    {
        if (businessObject is null)
            return BadRequest();

        //We need to check the object level rules
        //for the business object BEFORE we check IsValid. This is to enforce / clear out
        //any object level rules that may exist.
        businessObject.CheckRules();

        if (!businessObject.IsValid)
        {
            return BadRequest(businessObject);
        }

        await businessObject.SaveAndMergeAsync();

        if (!businessObject.IsValid)
        {
            return BadRequest(businessObject);
        }

        return null;
    }

    protected async Task<IActionResult> CreateAsync<T, TModel>(
        T businessObject,
        Func<T, TModel> modelMapping,
        Uri createdAt)
    where T : IBusinessObject
    {
        return await SaveAsyncInternal((IBusinessBase)businessObject) ??
           Created(createdAt, modelMapping(businessObject));
    }

    protected async Task<IActionResult> UpdateAsync<T, TModel>(
        T businessObject,
        Func<T, TModel> modelMapping)
        where T : IBusinessObject
    {
        return await SaveAsyncInternal((IBusinessBase)businessObject) ?? Ok(modelMapping(businessObject));
    }

    protected IActionResult BadRequest(IBusinessBase businessObject)
    {
        var rules = businessObject.GetBrokenRules();
        foreach (var rule in rules)
        {
            ModelState.AddModelError(rule.Property ?? "", rule.Description);
        }

        return BadRequest(ModelState);
    }

    [ApiExplorerSettings(IgnoreApi = true)]
    public static WrappedResult GetExceptionWrappedResult(Exception e, IWebHostEnvironment webHostEnvironment, bool? includeStack = null)
    {
        includeStack ??= webHostEnvironment.IsDevelopment();

        var result = new WrappedResult { Success = false };

        if (includeStack.Value)
        {
            result.Errors =
            [
                DefaultErrorMessage,
                new()
                {
                    Field = "Exception",
                    Errors = [e.Message, e.StackTrace ?? "No stack trace available"],
                },
            ];
        }
        else
        {
            result.Errors = [DefaultErrorMessage];
        }

        return result;
    }

    [ApiExplorerSettings(IgnoreApi = true)]
    public PaginationOptions GetPaginationOptions(
        int pageNumber = DefaultPageNumber,
        int pageSize = DefaultPageSize)
    {
        return new PaginationOptions
        {
            PageNumber = pageNumber < 1 ? DefaultPageNumber : pageNumber,
            PageSize = pageSize < 1 ? DefaultPageSize : pageSize,
        };
    }
}

using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Net;
using Ytg.AspNetCore.Controllers;

namespace Ytg.AspNetCore.Filters;

public class ErrorResultFilter : ExceptionFilterAttribute
{
    private readonly IWebHostEnvironment _webHostEnvironment;

    public ErrorResultFilter(IWebHostEnvironment webHostEnvironment)
    {
        _webHostEnvironment = webHostEnvironment;
    }

    public override void OnException(ExceptionContext context)
    {
        context.HttpContext.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
        context.Result = new ObjectResult(YtgControllerBase.GetExceptionWrappedResult(context.Exception, _webHostEnvironment));
        base.OnException(context);
    }
}

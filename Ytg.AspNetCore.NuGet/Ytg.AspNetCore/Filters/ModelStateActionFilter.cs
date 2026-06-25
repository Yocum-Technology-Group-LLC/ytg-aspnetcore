using Microsoft.AspNetCore.Mvc.Filters;
using Ytg.AspNetCore.Controllers;

namespace Ytg.AspNetCore.Filters;

public class ModelStateActionFilter : IAsyncActionFilter
{
    public Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var controller = context.Controller as YtgControllerBase;
        if (controller is null)
        {
            return next();
        }

        if (!controller.ModelState.IsValid)
        {
            context.Result = controller.WrappedInputError();
            return Task.CompletedTask;
        }

        return next();
    }
}

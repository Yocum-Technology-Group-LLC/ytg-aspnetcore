using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Ytg.AspNetCore.Filters;

public class FromBodyRequiredConvention : IActionModelConvention
{
    public void Apply(ActionModel action)
    {
        var parameterName = action.Parameters
            .Where(p => p.BindingInfo?.BindingSource?.CanAcceptDataFrom(BindingSource.Body) ?? false)
            .Select(p => p.ParameterName)
            .SingleOrDefault();

        if (parameterName is not null)
        {
            action.Filters.Add(new FromBodyRequiredActionFilter(parameterName));
            //have to readd this
            action.Filters.Add(new ModelStateActionFilter());
        }
    }

    private class FromBodyRequiredActionFilter : IActionFilter
    {
        private readonly string _parameterName;

        public FromBodyRequiredActionFilter(string parameterName)
        {
            _parameterName = parameterName;
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            if (!context.ActionArguments.TryGetValue(_parameterName, out var value) || value is null)
            {
                context.ModelState.AddModelError(_parameterName, "The body is required.");
            }
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
        }
    }
}

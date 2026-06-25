using Microsoft.ApplicationInsights;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Ytg.AspNetCore.Filters;

public class AppInsightsExceptionFilter : ExceptionFilterAttribute
{
    private readonly TelemetryClient _telemetryClient;

    public AppInsightsExceptionFilter(TelemetryClient telemetryClient)
    {
        _telemetryClient = telemetryClient;
    }

    public override void OnException(ExceptionContext context)
    {
        _telemetryClient.TrackException(context.Exception);
        base.OnException(context);
    }
}

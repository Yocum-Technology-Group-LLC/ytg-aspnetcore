# ytg-aspnetcore

This repo contains the ASP.NET Core packages for all YTG web API applications. It provides a standard base controller, exception handling middleware, action filters, and a Roslyn analyzer that enforces YTG API patterns at compile time.

## Packages

| Package | Description |
|---|---|
| `Ytg.AspNetCore` | Common middleware, DI patterns, and API conventions used in all YTG ASP.NET Core applications |
| `Ytg.AspNetCore.Analyzers` | Roslyn analyzers that enforce YTG ASP.NET Core patterns at compile time |

## Requirements

- .NET 10.0
- CSLA 10.1.0
- Ytg.Framework 10.0.0
- Microsoft.AspNetCore.OpenApi 10.0.0
- Microsoft.ApplicationInsights.AspNetCore 3.1.0

## Installation

```
dotnet add package Ytg.AspNetCore
dotnet add package Ytg.AspNetCore.Analyzers
```

## Usage

CSLA is an application framework that enables developers to build a business layer that encapsulates business logic and data access. `Ytg.AspNetCore` handles two concerns for every YTG API: consistent response shapes and automatic translation of domain exceptions to HTTP status codes.

**Base controller**

All controllers inherit `YtgControllerBase` instead of `Controller`. It provides helper methods that return a `WrappedResult` envelope, which always includes a `Success` flag, a `Body` on success, and `Errors` or `ModelErrors` on failure:

```csharp
public class OrdersController : YtgControllerBase
{
    public OrdersController(IWebHostEnvironment env) : base(env) { }

    [HttpGet("{id}")]
    public IActionResult Get(int id)
    {
        var order = // fetch order
        return WrappedOk(order);
    }
}
```

**Exception handling middleware**

Add `UseYtgExceptionHandling()` to the middleware pipeline. It catches exceptions thrown through the CSLA data portal and maps them to HTTP status codes:

| Exception | HTTP status |
|---|---|
| `DataNotFoundException` | 404 Not Found |
| `ObjectExistsException` | 409 Conflict |
| `DatabaseValidationException` | 400 Bad Request |
| `DatabaseOperationException` | 500 Internal Server Error |
| `SecurityException` | 403 Forbidden |

```csharp
app.UseYtgExceptionHandling();
app.UseCslaAuthenticationWrapper();
```

`UseCslaAuthenticationWrapper` wires the ASP.NET Core identity into the CSLA application context so business objects receive the current user automatically.

## License

MIT

## Maintainer

Yocum Technology Group LLC. These packages are maintained exclusively by YTG.

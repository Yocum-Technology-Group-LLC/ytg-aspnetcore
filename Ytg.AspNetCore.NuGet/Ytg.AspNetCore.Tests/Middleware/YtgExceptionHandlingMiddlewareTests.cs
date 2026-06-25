using Csla;
using FluentAssertions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Moq;
using System.Net;
using Ytg.AspNetCore.Middleware;
using Ytg.Framework.Exceptions;

namespace Ytg.UnitTest.Middleware;

[TestFixture]
public class YtgExceptionHandlingMiddlewareTests : TestBase<int>
{
    private Mock<ILogger<YtgExceptionHandlingMiddleware>> _mockLogger;
    private Mock<IWebHostEnvironment> _mockEnv;
    private DefaultHttpContext _httpContext;
    private MemoryStream _responseBody;

    [SetUp]
    public void SetUp()
    {
        _mockLogger = new Mock<ILogger<YtgExceptionHandlingMiddleware>>();
        _mockEnv = new Mock<IWebHostEnvironment>();
        _httpContext = new DefaultHttpContext();
        _responseBody = new MemoryStream();
        _httpContext.Response.Body = _responseBody;
    }

    private async Task<string> InvokeAndReadAsync(RequestDelegate next)
    {
        var middleware = new YtgExceptionHandlingMiddleware(_mockLogger.Object, next, _mockEnv.Object);
        await middleware.InvokeAsync(_httpContext);
        _responseBody.Seek(0, SeekOrigin.Begin);
        return await new StreamReader(_responseBody).ReadToEndAsync();
    }

    [Test]
    public async Task Should_Return_BadRequest_For_FactoryInvalidCriteriaException()
    {
        var ex = new FactoryInvalidCriteriaException("Invalid factory input.");
        var result = await InvokeAndReadAsync(_ => throw ex);

        _httpContext.Response.StatusCode.Should().Be((int)HttpStatusCode.BadRequest);
        _httpContext.Response.ContentType.Should().Be("application/json");
        result.Should().Contain("Invalid factory input");
        VerifyLogged(LogLevel.Trace, "Invalid factory input");
    }

    [Test]
    public async Task Should_Return_BadRequest_For_DatabaseValidationException()
    {
        var ex = new DatabaseValidationException("Database validation failed.");
        var result = await InvokeAndReadAsync(_ => throw ex);

        _httpContext.Response.StatusCode.Should().Be((int)HttpStatusCode.BadRequest);
        _httpContext.Response.ContentType.Should().Be("application/json");
        result.Should().Contain("Database validation failed");
        VerifyLogged(LogLevel.Trace, "Database validation failed");
    }

    [Test]
    public async Task Should_Return_BadRequest_For_DataPortalException_With_DatabaseValidationException()
    {
        var inner = new DatabaseValidationException("Validation inside DataPortal.");
        var ex = new DataPortalException("DataPortal error", inner);
        var result = await InvokeAndReadAsync(_ => throw ex);

        _httpContext.Response.StatusCode.Should().Be((int)HttpStatusCode.BadRequest);
        _httpContext.Response.ContentType.Should().Be("application/json");
        result.Should().Contain("Validation inside DataPortal");
        VerifyLogged(LogLevel.Trace, "Validation inside DataPortal");
    }

    [Test]
    public async Task Should_Return_InternalServerError_For_Root_DatabaseOperationException()
    {
        var ex = new DatabaseOperationException(111, "Root DB op error");
        var result = await InvokeAndReadAsync(_ => throw ex);

        _httpContext.Response.StatusCode.Should().Be((int)HttpStatusCode.InternalServerError);
        _httpContext.Response.ContentType.Should().Be("text/plain");
        result.Should().Contain("Root DB op error");
        VerifyLogged(LogLevel.Error, "Root DB op error");
    }
    [Test]
    public async Task Should_Return_InternalServerError_For_DatabaseOperationException_Inside_DataPortalException()
    {
        var inner = new DatabaseOperationException(111, "Wrapped DB op error");
        var ex = new DataPortalException("Outer exception", inner);
        var result = await InvokeAndReadAsync(_ => throw ex);

        _httpContext.Response.StatusCode.Should().Be((int)HttpStatusCode.InternalServerError);
        _httpContext.Response.ContentType.Should().Be("text/plain");
        result.Should().Contain("Wrapped DB op error");
        VerifyLogged(LogLevel.Error, "Wrapped DB op error");
    }

    [Test]
    public async Task Should_Return_Conflict_For_Root_ObjectExistsException()
    {
        var ex = new ObjectExistsException("UnitTestCustomer");
        var result = await InvokeAndReadAsync(_ => throw ex);

        _httpContext.Response.StatusCode.Should().Be((int)HttpStatusCode.Conflict);
        _httpContext.Response.ContentType.Should().Be("application/json");
        result.Should().Contain("UnitTestCustomer");
        VerifyLogged(LogLevel.Trace, "UnitTestCustomer");
    }
    [Test]
    public async Task Should_Return_Conflict_For_ObjectExistsException_Inside_DataPortalException()
    {
        var inner = new ObjectExistsException("Wrapped UnitTestCustomer");
        var ex = new DataPortalException("Outer exception", inner);
        var result = await InvokeAndReadAsync(_ => throw ex);

        _httpContext.Response.StatusCode.Should().Be((int)HttpStatusCode.Conflict);
        _httpContext.Response.ContentType.Should().Be("application/json");
        result.Should().Contain("Wrapped UnitTestCustomer");
        VerifyLogged(LogLevel.Trace, "Wrapped UnitTestCustomer");
    }

    [Test]
    public async Task Should_Return_NotFound_For_Root_DataNotFoundException_And_No_Message()
    {
        var ex = new DataNotFoundException("Data not found.");
        var result = await InvokeAndReadAsync(_ => throw ex);

        _httpContext.Response.StatusCode.Should().Be((int)HttpStatusCode.NotFound);
        _httpContext.Response.ContentType.Should().Be("application/json");
        result.Should().BeEmpty();
        VerifyLogged(LogLevel.Trace, "Data not found");
    }
    [Test]
    public async Task Should_Return_NotFound_For_DataNotFoundException_Inside_DataPortalException()
    {
        var inner = new DataNotFoundException("Data not found.");
        var ex = new DataPortalException("Outer exception", inner);
        var result = await InvokeAndReadAsync(_ => throw ex);

        _httpContext.Response.StatusCode.Should().Be((int)HttpStatusCode.NotFound);
        _httpContext.Response.ContentType.Should().Be("application/json");
        result.Should().BeEmpty();
        VerifyLogged(LogLevel.Trace, "Data not found");
    }
    [Test]
    public async Task Should_Return_Forbidden_For_Root_SecurityException()
    {
        var ex = new Csla.Security.SecurityException("Access denied.");

        var result = await InvokeAndReadAsync(_ => throw ex);

        _httpContext.Response.StatusCode.Should().Be((int)HttpStatusCode.Forbidden);
        _httpContext.Response.ContentType.Should().Be("application/json");
        result.Should().Contain("Access denied");
        VerifyLogged(LogLevel.Error, "Access denied");
    }
    [Test]
    public async Task Should_Return_Forbidden_For_SecurityException_Inside_DataPortalException()
    {
        var inner = new Csla.Security.SecurityException("Wrapped Access denied.");
        var ex = new DataPortalException("Outer exception", inner);
        var result = await InvokeAndReadAsync(_ => throw ex);

        _httpContext.Response.StatusCode.Should().Be((int)HttpStatusCode.Forbidden);
        _httpContext.Response.ContentType.Should().Be("application/json");
        result.Should().Contain("Wrapped Access denied");
        VerifyLogged(LogLevel.Error, "Wrapped Access denied");
    }
    [Test]
    public async Task Should_Return_InternalServerError_With_PlainText_For_YtgDatabaseException_In_Development()
    {
        _mockEnv.SetupGet(e => e.EnvironmentName).Returns("Development");
        var ytgDbEx = new YtgDatabaseException("DB error")
        {
            Errors = new[] { "Err1", "Err2" }
        };
        var dataPortalEx = new DataPortalException("Wrapped error", ytgDbEx);

        var result = await InvokeAndReadAsync(_ => throw dataPortalEx);

        _httpContext.Response.StatusCode.Should().Be((int)HttpStatusCode.InternalServerError);
        _httpContext.Response.ContentType.Should().Be("text/plain");
        result.Should().Contain("DATABASE EXCEPTION").And.Contain("Err1").And.Contain("Err2");
        VerifyLogged(LogLevel.Error, "Database  Exception occurred");
    }

    [Test]
    public async Task Should_Return_InternalServerError_With_PlainText_For_Generic_Exception_In_Development()
    {
        _mockEnv.SetupGet(e => e.EnvironmentName).Returns("Development");
        var ex = new Exception("Unhandled app exception");

        var result = await InvokeAndReadAsync(_ => throw ex);

        _httpContext.Response.StatusCode.Should().Be((int)HttpStatusCode.InternalServerError);
        _httpContext.Response.ContentType.Should().Be("text/plain");
        result.Should().Contain("APPLICATION EXCEPTION");
        VerifyLogged(LogLevel.Error, "Application  Exception occurred");
    }

    [Test]
    public async Task Should_Return_InternalServerError_With_PlainText_For_Generic_Exception_In_Production()
    {
        _mockEnv.SetupGet(e => e.EnvironmentName).Returns("Production");
        var ex = new Exception("Unhandled app exception");

        var result = await InvokeAndReadAsync(_ => throw ex);

        _httpContext.Response.StatusCode.Should().Be((int)HttpStatusCode.InternalServerError);
        result.Should().BeEmpty();
        VerifyLogged(LogLevel.Error, "Application  Exception occurred");
    }

    private void VerifyLogged(LogLevel level, string expected)
    {
        _mockLogger.Verify(l => l.Log(
            level,
            It.IsAny<EventId>(),
            It.Is<It.IsAnyType>((v, t) => v != null && v.ToString()!.Contains(expected)),
            It.IsAny<Exception>(),
            It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }
}
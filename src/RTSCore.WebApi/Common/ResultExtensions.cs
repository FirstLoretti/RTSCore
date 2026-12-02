using Microsoft.AspNetCore.Mvc;

using RTSCore.Domain.Common;
using RTSCore.Domain.Errors;

namespace RTSCore.WebApi.Common;

public static class ResultExtensions
{
    public static IActionResult ToActionResult(this Result result, HttpContext httpContext) =>
        result.IsSuccess
            ? new NoContentResult()
            : ToProblemDetails(result.Error, httpContext);

    public static IActionResult ToActionResult<T>(this Result<T> result, HttpContext httpContext) =>
    result.IsSuccess
        ? new OkObjectResult(result.Value)
        : ToProblemDetails(result.Error, httpContext);


    private static ObjectResult ToProblemDetails(Error error, HttpContext httpContext)
    {
        var statusCode = (int)error.Type;

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = error.Code,
            Detail = error.Message,
            Instance = httpContext.Request.Path
        };

        return new ObjectResult(problemDetails) { StatusCode = statusCode };
    }
}
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TaskFlowAPI.Exceptions;

namespace TaskFlowAPI.Extensions;

public static class ExceptionMiddlewareExtensions
{
    /// <summary>
    /// Week 8: Students enable global error handling using this extension method.
    /// For now it simply surfaces the default developer exception page.
    /// </summary>
    public static void UseTaskFlowExceptionHandler(this WebApplication app)
    {
        // TODO Week 8: Replace with custom exception handler middleware that translates domain exceptions into ProblemDetails responses.
        app.UseExceptionHandler(exceptionApp =>
        {
            exceptionApp.Run(async context =>
            {
                var exceptionHandlerFeature = context.Features.Get<IExceptionHandlerFeature>();
                var exception = exceptionHandlerFeature?.Error;

                var problemDetails = new ProblemDetails
                {
                    Title = "An unexpected error occurred.",
                    Detail = exception?.Message,
                    Status = StatusCodes.Status500InternalServerError,
                    Type = "https://httpstatuses.com/500"
                };

                if (exception is TaskNotFoundException notFound)
                {
                    problemDetails.Title = "Task not found";
                    problemDetails.Detail = notFound.Message;
                    problemDetails.Status = StatusCodes.Status404NotFound;
                    problemDetails.Type = "https://httpstatuses.com/404";
                }

                context.Response.ContentType = "application/problem+json";
                context.Response.StatusCode = problemDetails.Status ?? StatusCodes.Status500InternalServerError;
                await context.Response.WriteAsJsonAsync(problemDetails);
            });
        });
    }
}

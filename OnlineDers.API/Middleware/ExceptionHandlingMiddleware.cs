using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OnlineDers.Data;
using OnlineDers.Entities;

namespace OnlineDers.API.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionHandlingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, IServiceScopeFactory scopeFactory, IProblemDetailsService problemDetails)
        {
            try
            {
                await _next(context);

                if (context.Response.StatusCode == StatusCodes.Status404NotFound && !context.Response.HasStarted)
                {
                    await problemDetails.WriteAsync(new ProblemDetailsContext
                    {
                        HttpContext = context,
                        ProblemDetails = new ProblemDetails
                        {
                            Status = StatusCodes.Status404NotFound,
                            Title = "Not Found",
                            Detail = "The requested resource was not found."
                        }
                    });
                }
            }
            catch (Exception ex)
            {
                try
                {
                    using var scope = scopeFactory.CreateScope();
                    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                    Guid? userId = null;
                    var sub = context.User?.FindFirst("sub")?.Value;
                    if (Guid.TryParse(sub, out var parsed)) userId = parsed;

                    db.ErrorLogs.Add(new ErrorLog
                    {
                        Message = ex.Message,
                        StackTrace = ex.StackTrace,
                        Endpoint = context.Request.Path.Value,
                        Method = context.Request.Method,
                        UserId = userId,
                        TraceId = context.TraceIdentifier,
                        LoggedAt = DateTime.UtcNow
                    });
                    await db.SaveChangesAsync();
                }
                catch { }

                context.Response.Clear();
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                await problemDetails.WriteAsync(new ProblemDetailsContext
                {
                    HttpContext = context,
                    ProblemDetails = new ProblemDetails
                    {
                        Status = StatusCodes.Status500InternalServerError,
                        Title = "Internal Server Error",
                        Detail = "An unexpected error occurred."
                    }
                });
            }
        }
    }
}



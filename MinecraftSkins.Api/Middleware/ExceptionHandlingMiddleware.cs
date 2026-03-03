using MinecraftSkins.Services.Exceptions;
using Microsoft.AspNetCore.Mvc;
namespace MinecraftSkins.Api.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        public ExceptionHandlingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch(NotFoundException ex)
            {
                await WriteProblem(context, 404, ex.Message);
            }
            catch (ConflictException ex)
            {
                await WriteProblem(context, 409, ex.Message);
            }
            catch (ServiceUnavailableException ex)
            {
                await WriteProblem(context, 503, ex.Message);
            }
            catch (Exception)
            {
                await WriteProblem(context, 500, "Internal server error.");
            }
        }

        private static async Task WriteProblem(
        HttpContext context,
        int statusCode,
        string message)
        {
            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/problem+json";

            var problem = new ProblemDetails
            {
                Status = statusCode,
                Title = message
            };

            await context.Response.WriteAsJsonAsync(problem);
        }
    }
}

using System.Net;
using System.Text.Json;

namespace AquaCulture.CreativeSoftware.WebApi.Middleware
{
    public class ErrorHandlingMiddleware
    {
        private readonly RequestDelegate _next;

        public ErrorHandlingMiddleware(RequestDelegate next)
        {
                _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptions(context, ex);
            }
        }

        private static Task HandleExceptions(HttpContext context, Exception ex)
        {
            var code = HttpStatusCode.InternalServerError;
            var errorId = Guid.NewGuid();
            var result = JsonSerializer.Serialize(new
            {
                error = "Error occured, please contact the administrator for more detail",
                errorId = errorId
            });
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)code;
            return context.Response.WriteAsJsonAsync(result);
        }
    }
}

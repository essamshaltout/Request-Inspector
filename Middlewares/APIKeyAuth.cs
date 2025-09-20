using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace RequestInspector.Middlewares
{
    // You may need to install the Microsoft.AspNetCore.Http.Abstractions package into your project
    public class APIKeyAuth
    {
        private readonly RequestDelegate _next;

        public APIKeyAuth(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            if (!context.Request.Query.ContainsKey("apikey") || context.Request.Query["apikey"] != "12345")
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsync("Unauthorized: Missing or invalid API key");
                return;
            }
            await _next(context);
        }
    }

    // Extension method used to add the middleware to the HTTP request pipeline.
    public static class UseAPIKeyAuthExtensions
    {
        public static IApplicationBuilder UseAPIKeyAuth(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<APIKeyAuth>();
        }
    }
}

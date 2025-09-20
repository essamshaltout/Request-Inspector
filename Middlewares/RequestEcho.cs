using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Primitives;
using System.Text.Json;
using System.Threading.Tasks;

namespace RequestInspector.Middlewares
{
    // You may need to install the Microsoft.AspNetCore.Http.Abstractions package into your project
    public class RequestEcho
    {
        private readonly RequestDelegate _next;

        public RequestEcho(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            using StreamReader reader = new StreamReader(context.Request.Body);
            string data = await reader.ReadToEndAsync();
            Dictionary<string, StringValues> body = QueryHelpers.ParseQuery(data);
            var response = new
            {
                method = context.Request.Method,
                path = context.Request.Path,
                headers = context.Request.Headers.ToDictionary(h => h.Key, h => h.Value.ToString()),
                queries = context.Request.Query.ToDictionary(q => q.Key, q => q.Value.ToString()),
                body = body
            };
            string json = JsonSerializer.Serialize(response, new JsonSerializerOptions
            {
                WriteIndented = true
            });
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsync(json);
        }
    }

    // Extension method used to add the middleware to the HTTP request pipeline.
    public static class MiddlewareExtensions
    {
        public static IApplicationBuilder UseRequestEcho(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<RequestEcho>();
        }
    }
}

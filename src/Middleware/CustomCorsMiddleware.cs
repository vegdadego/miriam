using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;

namespace mirian.Api.Middleware
{
    public class CustomCorsOptions
    {
        public string[] AllowedOrigins { get; set; } = Array.Empty<string>();
        public string[] AllowedMethods { get; set; } = new[] { "GET", "POST", "PUT", "DELETE", "OPTIONS" };
        public string[] AllowedHeaders { get; set; } = new[] { "*" };
    }

    public class CustomCorsMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly CustomCorsOptions _options;

        public CustomCorsMiddleware(RequestDelegate next, CustomCorsOptions options)
        {
            _next = next ?? throw new ArgumentNullException(nameof(next));
            _options = options ?? new CustomCorsOptions();
        }

        public async Task InvokeAsync(HttpContext context)
        {
            context.Request.Headers.TryGetValue("Origin", out StringValues originValues);
            var origin = originValues.FirstOrDefault();

            if (!string.IsNullOrEmpty(origin) && (_options.AllowedOrigins.Length == 0 || _options.AllowedOrigins.Contains(origin, StringComparer.OrdinalIgnoreCase)))
            {
                context.Response.Headers["Access-Control-Allow-Origin"] = origin;
                context.Response.Headers["Vary"] = "Origin";
                context.Response.Headers["Access-Control-Allow-Methods"] = string.Join(", ", _options.AllowedMethods);
                context.Response.Headers["Access-Control-Allow-Headers"] = string.Join(", ", _options.AllowedHeaders);
                context.Response.Headers["Access-Control-Allow-Credentials"] = "true";
            }

            // Preflight
            if (string.Equals(context.Request.Method, HttpMethods.Options, StringComparison.OrdinalIgnoreCase))
            {
                context.Response.StatusCode = StatusCodes.Status204NoContent;
                return;
            }

            await _next(context);
        }
    }
}

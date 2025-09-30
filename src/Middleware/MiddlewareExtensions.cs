using System;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace mirian.Api.Middleware
{
    public static class MiddlewareExtensions
    {
        public static IApplicationBuilder UseCustomExceptionHandling(this IApplicationBuilder app)
        {
            return app.UseMiddleware<ExceptionHandlingMiddleware>();
        }

        public static IApplicationBuilder UseCustomCors(this IApplicationBuilder app, Action<CustomCorsOptions>? configure = null)
        {
            var options = new CustomCorsOptions();
            configure?.Invoke(options);
            return app.UseMiddleware<CustomCorsMiddleware>(options);
        }

        public static IApplicationBuilder UseRequestValidation(this IApplicationBuilder app)
        {
            return app.UseMiddleware<RequestValidationMiddleware>();
        }

        // También registro rápido en IServiceCollection si se desea inyectar opciones más adelante
        public static IServiceCollection AddCustomCorsOptions(this IServiceCollection services, Action<CustomCorsOptions> configure)
        {
            var options = new CustomCorsOptions();
            configure?.Invoke(options);
            services.AddSingleton(options);
            return services;
        }
    }
}

⚙️ CARPETA: Middleware
=====================

🎯 PROPÓSITO:
Esta carpeta contiene middleware personalizado que se ejecuta en el pipeline de peticiones HTTP.

📄 ARCHIVOS QUE VAN AQUÍ:
- Middleware de autenticación personalizada
- Middleware de logging
- Middleware de manejo de errores
- Middleware de CORS personalizado
- Middleware de validación de requests

💡 EJEMPLOS DE ARCHIVOS:
- ExceptionHandlingMiddleware.cs
- RequestLoggingMiddleware.cs
- ApiKeyMiddleware.cs
- RateLimitingMiddleware.cs
- SecurityHeadersMiddleware.cs

📋 PLANTILLA BÁSICA:
public class MiMiddleware
{
    private readonly RequestDelegate _next;
    
    public MiMiddleware(RequestDelegate next)
    {
        _next = next;
    }
    
    public async Task InvokeAsync(HttpContext context)
    {
        // Lógica antes de la siguiente middleware
        await _next(context);
        // Lógica después de la siguiente middleware
    }
}
🎮 CARPETA: Controllers
======================

🎯 PROPÓSITO:
Esta carpeta contiene los controladores de ASP.NET Core que manejan las peticiones HTTP.

📄 ARCHIVOS QUE VAN AQUÍ:
- Controladores de API (ApiController)
- Controladores MVC
- Controladores base
- Controladores específicos por funcionalidad

💡 EJEMPLOS DE ARCHIVOS:
- HomeController.cs
- UserController.cs
- ProductController.cs
- AuthController.cs
- BaseApiController.cs

📋 PLANTILLA BÁSICA:
[ApiController]
[Route("api/[controller]")]
public class MiController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        // Lógica del endpoint
    }
}
🔧 CARPETA: Services
====================

🎯 PROPÓSITO:
Esta carpeta contiene la lógica de negocio de tu aplicación, separada de los controladores.

📄 ARCHIVOS QUE VAN AQUÍ:
- Servicios de negocio
- Servicios de aplicación
- Servicios de dominio
- Implementaciones de interfaces
- Servicios externos (APIs de terceros)

💡 EJEMPLOS DE ARCHIVOS:
- UserService.cs
- EmailService.cs
- PaymentService.cs
- NotificationService.cs
- FileUploadService.cs
- AuthenticationService.cs

📋 PLANTILLA BÁSICA:
public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly ILogger<UserService> _logger;
    
    public UserService(IUserRepository userRepository, ILogger<UserService> logger)
    {
        _userRepository = userRepository;
        _logger = logger;
    }
    
    public async Task<UserResponseDto> CreateUserAsync(CreateUserDto dto)
    {
        // Lógica de negocio
    }
}

📁 SUBCARPETA: Contracts/
Contiene las interfaces (contratos) que implementan estos servicios.
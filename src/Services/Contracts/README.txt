📋 SUBCARPETA: Contracts (Interfaces)
====================================

🎯 PROPÓSITO:
Esta subcarpeta contiene las interfaces que definen los contratos para los servicios.

📄 ARCHIVOS QUE VAN AQUÍ:
- Interfaces de servicios de negocio
- Interfaces de repositorios
- Interfaces de servicios externos
- Contratos para dependency injection
- Interfaces base/genéricas

💡 EJEMPLOS DE ARCHIVOS:
- IUserService.cs
- IEmailService.cs
- IPaymentService.cs
- IRepository.cs
- IUnitOfWork.cs
- INotificationService.cs

📋 PLANTILLA BÁSICA:
public interface IUserService
{
    Task<UserResponseDto> GetUserByIdAsync(int id);
    Task<UserResponseDto> CreateUserAsync(CreateUserDto dto);
    Task<bool> UpdateUserAsync(int id, UpdateUserDto dto);
    Task<bool> DeleteUserAsync(int id);
    Task<IEnumerable<UserResponseDto>> GetUsersAsync();
}

🔍 BENEFICIOS:
- Facilita las pruebas unitarias (mocking)
- Implementa el principio de inversión de dependencias
- Permite cambiar implementaciones fácilmente
- Mejora la arquitectura limpia del proyecto

💡 CONVENCIÓN DE NOMBRES:
- Todas las interfaces comienzan con "I"
- Ejemplo: IUserService, IEmailService, IRepository<T>
📦 SUBCARPETA: DTOs (Data Transfer Objects)
============================================

🎯 PROPÓSITO:
Esta subcarpeta contiene objetos específicos para transferir datos entre diferentes capas de la aplicación.

📄 ARCHIVOS QUE VAN AQUÍ:
- Request DTOs (datos de entrada)
- Response DTOs (datos de salida)
- DTOs para APIs externas
- DTOs de mapeo entre entidades
- DTOs de validación

💡 EJEMPLOS DE ARCHIVOS:
- CreateUserDto.cs
- UpdateUserDto.cs
- UserResponseDto.cs
- LoginRequestDto.cs
- ProductListDto.cs
- ApiResponseDto.cs

📋 PLANTILLA REQUEST DTO:
public class CreateUserDto
{
    [Required]
    [EmailAddress]
    public string Email { get; set; }
    
    [Required]
    [MinLength(6)]
    public string Password { get; set; }
}

📋 PLANTILLA RESPONSE DTO:
public class UserResponseDto
{
    public int Id { get; set; }
    public string Email { get; set; }
    public string FullName { get; set; }
    public DateTime CreatedAt { get; set; }
    // No incluir campos sensibles como contraseñas
}
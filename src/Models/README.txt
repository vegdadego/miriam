📊 CARPETA: Models
==================

🎯 PROPÓSITO:
Esta carpeta contiene las clases que representan la estructura de datos de tu aplicación.

📄 ARCHIVOS QUE VAN AQUÍ:
- Entidades del dominio
- Modelos de datos para Entity Framework
- ViewModels para MVC
- Modelos de configuración
- Enums relacionados con el dominio

💡 EJEMPLOS DE ARCHIVOS:
- User.cs
- Product.cs
- Order.cs
- Category.cs
- ApplicationUser.cs
- StatusEnum.cs

📋 PLANTILLA BÁSICA:
public class MiModelo
{
    public int Id { get; set; }
    public string Name { get; set; }
    public DateTime CreatedAt { get; set; }
    
    // Propiedades adicionales
    // Métodos del dominio si aplica
}

📁 SUBCARPETA: DTOs/
Contiene Data Transfer Objects para transferir datos entre capas.
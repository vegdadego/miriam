📌 CARPETA: Attributes
====================

🎯 PROPÓSITO:
Esta carpeta contiene atributos personalizados para tu aplicación C#.

📄 ARCHIVOS QUE VAN AQUÍ:
- Atributos de validación personalizados
- Atributos de autorización
- Atributos de filtros de acción
- Atributos de configuración
- Cualquier atributo personalizado que extienda System.Attribute

💡 EJEMPLOS DE ARCHIVOS:
- ValidateEmailAttribute.cs
- RequirePermissionAttribute.cs
- ApiKeyAuthAttribute.cs
- CacheAttribute.cs
- LogActionAttribute.cs

📋 PLANTILLA BÁSICA:
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
public class MiAtributoPersonalizadoAttribute : Attribute
{
    // Implementación del atributo
}
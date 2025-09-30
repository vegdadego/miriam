using mirian.Api.Middleware;
using mirian.Api.Services;
using mirian.Api.Services.Contracts;

var builder = WebApplication.CreateBuilder(args);

// Definición de la política CORS (en produccion reemplazar AllowAnyOrigin por orígenes concretos)
builder.Services.AddCors(options =>
{
	options.AddPolicy("AllowFrontendApp", policy =>
	{
		policy.AllowAnyOrigin()
			  .AllowAnyHeader()
			  .AllowAnyMethod();
	});
});

// Agregar servicios al contenedor
builder.Services.AddControllers().AddNewtonsoftJson();

// Registrar servicios de negocio en DI como Scoped (mejor para servicios con estado por petición)
builder.Services.AddScoped<ICdtos, Cdtos>();

var app = builder.Build();

// Middleware global de manejo de excepciones
app.UseMiddleware<ExceptionHandlingMiddleware>();

// Habilitar HTTPS
app.UseHttpsRedirection();

// Aplicar política CORS nombrada
app.UseCors("AllowFrontendApp");

// Middleware de validación de requests (custom)
app.UseRequestValidation();

app.UseAuthorization();

// Enrutamiento a controladores
app.MapControllers();

app.Run();

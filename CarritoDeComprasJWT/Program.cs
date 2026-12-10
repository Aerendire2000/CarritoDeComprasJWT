using CarritoDeComprasJWT.Core.Interfaces;
using CarritoDeComprasJWT.Core.Services;
using CarritoDeComprasJWT.Infrastructure.Data;
using CarritoDeComprasJWT.Infrastructure.ExternalApis;
using CarritoDeComprasJWT.Infrastructure.Pagos;
using CarritoDeComprasJWT.Infrastructure.Repositories;
using CarritoDeComprasJWT.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Diagnostics;
using System.Reflection;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;


// Crea el constructor de la aplicación y carga la configuración del proyecto.
var builder = WebApplication.CreateBuilder(args);

// Registra los controladores para atender las peticiones HTTP de la API.

builder.Services.AddControllers();

// Habilita la exploración de endpoints y la documentación Swagger/OpenAPI.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(config =>
{
    // titulo y descripcion que se ven arriba en Swagger UI
    config.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "API Carrito de Compras",
        Version = "v1",
        Description = "Catalogo de productos, carrito con JWT, pagos con Yape o tarjeta y conversion de moneda."
    });

    // comentarios XML (///) de la API y del Core para que salgan las descripciones
    var xmlApi = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    config.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlApi));
    config.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, "CarritoDeComprasJWT.Core.xml"));

    // Permite introducir un token JWT desde la interfaz de Swagger.
    config.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Pega solo el token, sin la palabra Bearer"
    });
    config.AddSecurityRequirement(documento => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", documento)] = new List<string>()
    });
});
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Inyeccion de dependencias: cuando se pida la interfaz se entrega la clase concreta.
// Core define las interfaces, Infrastructure las implementa y la API solo las usa.
builder.Services.AddScoped<ICarritoRepository, CarritoRepository>();
builder.Services.AddScoped<IProductoRepository, ProductoRepository>();
builder.Services.AddScoped<ICarritoService, CarritoService>();
builder.Services.AddScoped<ITokenService, TokenService>();

// Singleton: una sola instancia para toda la app (los cupones no cambian)
builder.Services.AddSingleton<ICuponService, CuponService>();

// Keyed services: varias implementaciones de la misma interfaz, cada una con su clave
builder.Services.AddKeyedScoped<IPasarelaPago, PagoYapeService>("yape");
builder.Services.AddKeyedScoped<IPasarelaPago, PagoTarjetaService>("tarjeta");

// APIs externas: las URL y API keys se leen de la seccion "ExternalApis" del appsettings
builder.Services.Configure<ExternalApisOptions>(builder.Configuration.GetSection(ExternalApisOptions.SectionName));
// AddHttpClient registra el servicio como Transient y reutiliza las conexiones HTTP
builder.Services.AddHttpClient<ITipoCambioService, TipoCambioService>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(10);
});

// Obtiene la clave usada para firmar y validar los tokens JWT.
var key = Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!);

// Configura la autenticación mediante tokens JWT Bearer.
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(key),
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidateAudience = true,
            ValidAudience = builder.Configuration["Jwt:Audience"],
            // Rechaza tokens expirados.
            ValidateLifetime = true,
        };
    });



// Construye la aplicación con todos los servicios registrados.
var app = builder.Build();

// Devuelve una respuesta JSON controlada cuando se produce una excepción no gestionada.
app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        context.Response.StatusCode = 500;
        context.Response.ContentType = "application/json";
        var exceptionHandlerPathFeature = context.Features.Get<IExceptionHandlerPathFeature>();
        if (exceptionHandlerPathFeature?.Error != null)
        {
            var errorResponse = new
            {
                Message = "Ocurrió un error en el servidor.",
                Detail = exceptionHandlerPathFeature.Error.Message,
                HoraUTC = DateTime.UtcNow
            };
            await context.Response.WriteAsJsonAsync(errorResponse);
        }
    });
});

// Crea o actualiza la estructura de la base de datos aplicando las migraciones pendientes.
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    dbContext.Database.Migrate();
}

// Activa Swagger solamente en el entorno de desarrollo.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(config =>
    {
        config.DocumentTitle = "Docs - Carrito API";
    });
}

// Redirige las peticiones HTTP a HTTPS.
app.UseHttpsRedirection();

// Habilita la lectura y validación de la identidad basada en JWT.
app.UseAuthentication();

// Aplica las reglas de autorización definidas en los endpoints.
app.UseAuthorization();

// Expone las acciones de los controladores como endpoints HTTP.
app.MapControllers();

// Inicia el servidor web.
app.Run();

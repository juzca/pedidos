using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Pedidos.Data;
using Pedidos.Models;
using Pedidos.Repository;
using Pedidos.Services;
using System.Text;
using System.Text.Json;
var builder = WebApplication.CreateBuilder(args);
//configuracion de JWT

var jwtSettings = builder.Configuration.GetSection("Jwt");
var key = Encoding.UTF8.GetBytes(jwtSettings["Key"]!);
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(key)
    };
});
//Crear conext con BD y la conexion a la BD
builder.Services.AddDbContext<DataContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
//Inyectar el repositorio
builder.Services.AddScoped<IClienteRepository, ClienteRepository>();
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<IPedidoRepository, PedidoRepository>();
builder.Services.AddScoped<IProductoRepository, ProductoRepository>();
builder.Services.AddScoped<IProductoPedidoRepository, ProductoPedidoRepository>();
builder.Services.AddScoped<ClienteService>();
builder.Services.AddScoped<PedidoServices>();
builder.Services.AddScoped<UsuarioServices>();
builder.Services.AddScoped<ProductoServices>();
builder.Services.AddScoped<ProductoPedidoServices>();
// Add services to the container.

builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
});
//configuracion de swagger para mostrar la documentacion de la API
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
var RunMigrations = app.Configuration.GetValue<bool>("RunMigrations"); // Cambia a false si no quieres ejecutar las migraciones automáticamente
app.UseCors(policy =>
    policy.AllowAnyHeader()
          .AllowAnyMethod()
          .WithOrigins("http://localhost", "http://localhost:4200", "http://localhost:8081")); // La URL de tu Angular

//configurar jwt pipeline
//app.UseHttpsRedirection();
app.UseAuthentication(); // 1. ¿Quién eres?
app.UseAuthorization();  // 2. ¿Tienes permiso?

// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
    app.UseSwagger();
    app.UseSwaggerUI();
//}
app.MapControllers();

// Bloque para crear la base de datos y tablas al iniciar el contenedor
if (RunMigrations)
{
    using (var scope = app.Services.CreateScope())
    {
        var services = scope.ServiceProvider;
        try
        {
            var context = services.GetRequiredService<DataContext>();
            context.Database.Migrate(); // Esto aplica las migraciones de EF Core automáticamente
            Console.WriteLine("✅ Base de datos sincronizada correctamente.");
            // --- INICIO DEL SEEDING ---
            // Verificamos si la tabla de Usuarios está vacía
            if (!context.Usuarios.Any())
            {
                context.Usuarios.Add(new Usuario
                {
                    Email = "jmuzca@gmail.com",
                    PasswordHast = "123456", // Nota: Si usas hashing en el login, asegúrate que coincida
                    Rol = "Admin",
                    Edad = 43
                });

                context.SaveChanges();
                Console.WriteLine("👤 Usuario inicial creado con éxito.");
            }
            if (!context.Productos.Any())
            {
                context.Productos.AddRange(
                    new Producto { Nombre = "Laptop Pro 15\"", StockNo = 15, Precio = 1250.00m },
                    new Producto { Nombre = "Mouse Inalámbrico", StockNo = 100, Precio = 25.50m },
                    new Producto { Nombre = "Monitor 24\" Full HD", StockNo = 30, Precio = 185.00m },
                    new Producto { Nombre = "Teclado Mecánico RGB", StockNo = 45, Precio = 75.99m },
                    new Producto { Nombre = "Silla Ergonómica", StockNo = 10, Precio = 210.00m },
                    new Producto { Nombre = "Escritorio Elevable", StockNo = 5, Precio = 350.00m },
                    new Producto { Nombre = "Cuaderno Profesional", StockNo = 200, Precio = 4.50m },
                    new Producto { Nombre = "Pack Lapiceros (12 unidades)", StockNo = 150, Precio = 12.00m }
                );
                context.SaveChanges();
                Console.WriteLine("📦 Catálogo de productos inicializado con éxito.");
            }
            // --- FIN DEL SEEDING ---
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Error al sincronizar la BD: {ex.Message}");
        }
    }
}
app.Run();

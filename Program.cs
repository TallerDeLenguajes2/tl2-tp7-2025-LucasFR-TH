using repositorioProducto;
using repositorioPresupuesto;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Configurar Swagger con más detalles
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "API de Productos y Presupuestos",
        Description = "API para gestionar productos y presupuestos",
        Version = "v1"
    });
});

// Registrar repositorios como servicios
builder.Services.AddScoped<ProductoRepository>();
builder.Services.AddScoped<PresupuestosRepository>();

// Configurar CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        builder =>
        {
            builder.AllowAnyOrigin()
                   .AllowAnyMethod()
                   .AllowAnyHeader();
        });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "API de Productos y Presupuestos v1");
        c.RoutePrefix = "swagger";
    });
}

// Habilitar CORS
app.UseCors("AllowAll");

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// Ensure database directory exists
var dbPath = Path.GetDirectoryName(Path.Combine(builder.Environment.ContentRootPath, "Db/Tienda.db"));
if (!Directory.Exists(dbPath))
{
    Directory.CreateDirectory(dbPath);
}

app.Run();

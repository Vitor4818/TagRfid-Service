using Microsoft.EntityFrameworkCore;
using TagRfidData; // Seu DbContext
using TagRfidBusiness; // Seu Service


var builder = WebApplication.CreateBuilder(args);

// Configurar conexão com o PostgreSQL
builder.Services.AddDbContext<TagData>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Registrar services
builder.Services.AddScoped<TagService>();

// Adicionar controllers
builder.Services.AddControllers();

// Configurar Swagger / OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// Serviço de negócios
builder.Services.AddScoped<MotoService>();

// Listener em background
builder.Services.AddHostedService<MotoEventListener>();


var app = builder.Build();

// Middleware de desenvolvimento
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// HTTPS
app.UseHttpsRedirection();

// Mapear controllers
app.MapControllers();

app.Run();

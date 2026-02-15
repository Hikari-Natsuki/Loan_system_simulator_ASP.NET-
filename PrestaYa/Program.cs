using Microsoft.EntityFrameworkCore;
using PrestaYa.Developer.Data;
using PrestaYa.Developer.Service;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<ClientService>();  // SI NO SE AGREGA ESTO
builder.Services.AddScoped<LoanService>();    // TODO SE JODE PORQUE NO SE INYECTA EL SERVICIO 
builder.Services.AddScoped<PaymentService>(); //EN EL CONTROLLER, SI NO SE AGREGA ESTO

// Configurar DbContext para SQL Server
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();

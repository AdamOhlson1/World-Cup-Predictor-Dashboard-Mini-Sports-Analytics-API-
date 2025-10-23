using Microsoft.EntityFrameworkCore;
using WorldCupPredictor.API.Data;
using WorldCupPredictor.API.Services;

var builder = WebApplication.CreateBuilder(args);

// Lägg till DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
{
    // Försök först hämta från miljövariabel, annars från appsettings
    var connectionString = Environment.GetEnvironmentVariable("WCP_DB_CONNECTION")
        ?? builder.Configuration.GetConnectionString("DefaultConnection");

    options.UseSqlServer(connectionString);
});


// Lägg till services
builder.Services.AddScoped<OpenFootballService>();
builder.Services.AddScoped<PredictionService>();

// Lägg till controllers
builder.Services.AddControllers();

// Lägg till Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

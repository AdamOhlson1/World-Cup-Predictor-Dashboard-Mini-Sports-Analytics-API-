using Microsoft.EntityFrameworkCore;
using WorldCupPredictor.API.Data;
using WorldCupPredictor.API.Services;

var builder = WebApplication.CreateBuilder(args);

// ----- Lägg till DbContext -----
builder.Services.AddDbContext<AppDbContext>(options =>
{

    var connectionString = Environment.GetEnvironmentVariable("WCP_DB_CONNECTION")
        ?? builder.Configuration.GetConnectionString("DefaultConnection");

    options.UseSqlServer(connectionString);
});

// ----- Lägg till services -----
builder.Services.AddScoped<OpenFootballService>();
builder.Services.AddScoped<PredictionService>();

builder.Services.AddControllers()
    .AddJsonOptions(o =>
    {
        o.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });

// ----- Lägg till CORS för frontend -----
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173")  // Din React frontend URL
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// ----- Lägg till Swagger -----
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// ----- Middleware -----
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// ----- CORS måste komma innan Authorization -----
app.UseCors("AllowFrontend");

app.UseAuthorization();

app.MapControllers();

app.Run();

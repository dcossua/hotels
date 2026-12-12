using System.Text.Json.Serialization;
using hotels.Data;
using hotels.Repositories;
using hotels.Repositories.Impl;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

// Configuring database
var appDataPath = Path.Combine(builder.Environment.ContentRootPath, "App_Data");
var databasePath = Path.Combine(appDataPath, "hotels.db");
builder.Services.AddDbContext<HotelsDbContext>(options => options.UseSqlite($"Data Source={databasePath}"));

// Configuring repository
builder.Services.AddScoped<IHotelRepository, DbHotelRepository>();

// Configuring Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// JSON serialization (enums as strings)
builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

var app = builder.Build();

// Create the database and load the initial hotels the first time
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<HotelsDbContext>();
    DatabaseSeeder.Seed(db, Path.Combine(appDataPath, "hotels.json"));
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

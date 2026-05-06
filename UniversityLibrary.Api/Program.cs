using dotenv.net;
using Microsoft.EntityFrameworkCore;
using UniversityLibrary.Infrastructure.Persistence;
using UniversityLibrary.Application.Interfaces;
using UniversityLibrary.Infrastructure.Persistence.Repositories;

var builder = WebApplication.CreateBuilder(args);

// 1. Load Environment Variables at the very beginning
DotEnv.Load(options: new DotEnvOptions(envFilePaths: new[] { "../.env" }));
// 2. Get the connection string and inject the password
// Ensure the ConnectionString in appsettings.json has the placeholder ${DB_PASSWORD}
var dbPassword = Environment.GetEnvironmentVariable("DB_PASSWORD");
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")?
                        .Replace("${DB_PASSWORD}", dbPassword ?? "");
Console.WriteLine($"DB Password Loaded: {Environment.GetEnvironmentVariable("DB_PASSWORD")}");
// 3. Register Services (Dependency Injection)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
// Register the DbContext BEFORE builder.Build()
builder.Services.AddDbContext<LibraryDbContext>(options =>
    options.UseSqlServer(connectionString));

var app = builder.Build();

// 4. Configure the HTTP request pipeline (Middleware)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
// Add Controllers mapping if you are using them
// app.MapControllers(); 
app.MapControllers();
app.Run();

using DBAC.Repositories;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Dapper;
using Sangsukjai_Backend.Service; // ✅ ใช้ Service ไม่มี s
using FirebaseAdmin;
using Google.Apis.Auth.OAuth2;

var builder = WebApplication.CreateBuilder(args);

// 1. Load configuration
builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

// 2. Dapper mapping
DefaultTypeMap.MatchNamesWithUnderscores = true;

// 3. Register Repositories
builder.Services.AddScoped<IUserRepository>(provider =>
{
    var config = provider.GetRequiredService<IConfiguration>();
    var connectionString = config.GetConnectionString("Default");
    return new UserRepository(connectionString);
});

builder.Services.AddScoped<IPatientRepository>(provider =>
{
    var config = provider.GetRequiredService<IConfiguration>();
    var connectionString = config.GetConnectionString("Default");
    return new PatientRepository(connectionString);
});

// 4. Register FirebaseAuthService
builder.Services.AddSingleton<FirebaseAuthService>();

// 5. Register Controllers, AutoMapper, Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddAutoMapper(typeof(Program));

// 6. Init Firebase App (optional - skip if file not found in development)
var firebaseConfigPath = "firebase-service-account.json";
if (File.Exists(firebaseConfigPath))
{
    if (FirebaseApp.DefaultInstance == null)
    {
        FirebaseApp.Create(new AppOptions()
        {
            Credential = GoogleCredential.FromFile(firebaseConfigPath)
        });
    }
    Console.WriteLine("✅ Firebase initialized successfully.");
}
else
{
    Console.WriteLine("⚠️ Warning: firebase-service-account.json not found. Firebase features will be disabled.");
}

var app = builder.Build();

// 7. HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();

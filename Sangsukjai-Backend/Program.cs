using DBAC.Repositories;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Dapper;

var builder = WebApplication.CreateBuilder(args);

// 1. ลงทะเบียน Configuration
builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

// 2. ลงทะเบียน PatientRepository ด้วยการส่ง connection string
builder.Services.AddScoped<IPatientRepository>(provider =>
{
    var config = provider.GetRequiredService<IConfiguration>();
    var connectionString = config.GetConnectionString("Default");
    return new PatientRepository(connectionString);
});

// ในไฟล์ Program.cs
builder.Services.AddScoped<IUserRepository>(provider =>
{
    var config = provider.GetRequiredService<IConfiguration>();
    var connectionString = config.GetConnectionString("Default");
    return new UserRepository(connectionString);
});
DefaultTypeMap.MatchNamesWithUnderscores = true;

// 3. ลงทะเบียน Services อื่นๆ
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddAutoMapper(typeof(Program)); // หรือใช้ Assembly ที่อยู่ของ Profiles

var app = builder.Build();

// 4. Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
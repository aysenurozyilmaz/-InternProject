using Microsoft.EntityFrameworkCore;
using InternApi.Repositories; 
using InternApi.Models;

var builder = WebApplication.CreateBuilder(args);

// CORS ayarlarýný ekleme
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowUI", policy =>
    {
        policy.WithOrigins("https://localhost:7045") // UI projesinin adresi
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// DbContext ayarý
builder.Services.AddDbContext<InternApi.Models.RepositoryContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Controller ve Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// CORS'u aktif et
app.UseCors("AllowUI");

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();

app.Run();

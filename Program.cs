using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SimpleCrudApi.Data;
using SimpleCrudApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
// Enable CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod());
});
builder.Services.AddDbContext<DataContext>(opt => opt.UseInMemoryDatabase("SimpleCrudDb"));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// In-memory DB for demo
builder.Services.AddDbContext<DataContext>(opt => opt.UseInMemoryDatabase("SimpleCrudDb"));

var app = builder.Build();
app.UseCors(); // <-- must call this
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();

app.UseAuthorization();

app.MapControllers();

app.Run();

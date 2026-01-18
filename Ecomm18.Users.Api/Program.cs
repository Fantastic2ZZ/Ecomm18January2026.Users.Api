using Ecomm18.Users.Api.Middleware;
using Ecomm18.Users.Core;
using Ecomm18.Users.Infrastructure;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options
        .JsonSerializerOptions
        .Converters
        .Add(new JsonStringEnumConverter());
    });

builder.Services.AddInfrastructre(builder.Configuration);
builder.Services.AddCoreServices();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.UseGlobalExceptionMiddleware();

app.Run();

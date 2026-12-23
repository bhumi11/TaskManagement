using TaskManagement.Infrastructure.Extensions;
using TaskManagement.AppServices.Extensions;
using TaskManagement.Command.Extensions;
using TaskManagement.Queries.Extensions;
using TaskManagement.Api.Extensions; 
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddAppServices();
builder.Services.AddCommandHandlers();
builder.Services.AddQueryHandlers();
builder.Services.AddTransient<ExceptionMiddleware>(); 

var app = builder.Build();
app.UseMiddleware<RequestLoggingMiddleware>();
app.UseMiddleware<ExceptionMiddleware>();      
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

using TaskManagement.Infrastructure.Extensions;
using TaskManagement.AppServices.Extensions;
using TaskManagement.Command.Extensions;
using TaskManagement.Queries.Extensions;
using TaskManagement.Api.Extensions; 
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using TaskManagement.AppServices.Settings;
using System.Security.Claims;
using TaskManagement.Resources.Utils;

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

var jwtSection = builder.Configuration.GetSection(JwtSettings.SectionName);
builder.Services.Configure<JwtSettings>(jwtSection);

var jwt = jwtSection.Get<JwtSettings>();
if (string.IsNullOrWhiteSpace(jwt?.Key))
    throw new InvalidOperationException("Jwt:Key is not configured. Set it with user secrets.");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt.Issuer,
            ValidateAudience = true,
            ValidAudience = jwt.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
            ValidateLifetime = true
        };
    });

    builder.Services.AddAuthorization(options =>
{
    options.AddPolicy(AppConstants.Policies.AdminOnly,
        policy => policy.RequireRole(AppConstants.Roles.Admin));      // role-based

    options.AddPolicy(AppConstants.Policies.HasUserId,
        policy => policy.RequireClaim(ClaimTypes.NameIdentifier));    // claim-based
});

var app = builder.Build();
await app.SeedAdminAsync();

app.UseMiddleware<RequestLoggingMiddleware>();
app.UseMiddleware<ExceptionMiddleware>();      
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthentication(); 
app.UseAuthorization();

app.MapControllers();

app.Run();

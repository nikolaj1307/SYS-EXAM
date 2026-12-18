using System.Text;
using BackendForFrontend.GraphQL;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.IdentityModel.Tokens;
using Polly;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// JWT authentication
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],

            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(
                    builder.Configuration["JWT_KEY"]!)),

            RoleClaimType = "role"
        };
    });

// Authorisation policies
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("OrganiserOnly", policy =>
    {
        policy.RequireAuthenticatedUser();
        policy.RequireRole("Organiser");
    });
});

builder.Services
    .AddGraphQLServer()
    .AddQueryType<Query>()
    .AddAuthorization();

builder.Services.AddHttpClient(
        "EventService",
        client =>
        {
            client.BaseAddress = new Uri("http://eventservice:8080/");
            client.Timeout = TimeSpan.FromSeconds(2);
        })
    .AddResilienceHandler("EventCircuitBreaker", pipeline =>
    {
        pipeline.AddCircuitBreaker(new HttpCircuitBreakerStrategyOptions
        {
            FailureRatio = 0.5,
            SamplingDuration = TimeSpan.FromSeconds(10),
            MinimumThroughput = 4,
            BreakDuration = TimeSpan.FromSeconds(15)
        });
    });

builder.Services.AddHttpClient(
        "AttendanceVenueService",
        client =>
        {
            client.BaseAddress = new Uri("http://attendancevenueservice:8080/");
            client.Timeout = TimeSpan.FromSeconds(2);
        })
    .AddResilienceHandler("AttendanceVenueCircuitBreaker", pipeline =>
    {
        pipeline.AddCircuitBreaker(new HttpCircuitBreakerStrategyOptions
        {
            FailureRatio = 0.5,
            SamplingDuration = TimeSpan.FromSeconds(10),
            MinimumThroughput = 4,
            BreakDuration = TimeSpan.FromSeconds(15)
        });
    });

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapGraphQL();
app.MapControllers();

app.Run();
using BackendForFrontend.GraphQL;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services
    .AddGraphQLServer()
    .AddQueryType<Query>();

builder.Services.AddHttpClient(
    "AttendanceVenueService",
    client =>
    {
        client.BaseAddress = new Uri("http://attendancevenueservice:8080");
        client.Timeout = TimeSpan.FromSeconds(2);
    });

builder.Services.AddHttpClient(
    "EventService",
    client =>
    {
        client.BaseAddress = new Uri("http://eventservice:8080");
        client.Timeout = TimeSpan.FromSeconds(2);
    });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapGraphQL();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
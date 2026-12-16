var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

Console.WriteLine("Change");
app.MapGet("/info", (IConfiguration configuration, IHostEnvironment environment) =>
{
    return new
    {
        Greeting = configuration["Greeting"],
        Environment = environment.EnvironmentName,
        DbHost = configuration["Db:Host"],
        HasSecret = !string.IsNullOrWhiteSpace(configuration["Db:Password"]),
    };
});

app.Run();
var builder = WebApplication.CreateBuilder(args);

// Bind environment name from config
var envName = builder.Configuration["EnvironmentName"] ?? "unknown";

builder.Services.AddSingleton(new EnvInfo(envName));
builder.Services.AddControllers();

var app = builder.Build();

app.MapGet("/env", (EnvInfo env) =>
{
    return new { environment = env.Name };
});

app.MapControllers();
app.Run();

public record EnvInfo(string Name);

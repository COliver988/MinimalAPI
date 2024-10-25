var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello World!");
app.MapPost("/", () => "success");
app.MapGet("/exception", () => 
{
    throw new InvalidOperationException("Sample Exception");
});

app.Run();

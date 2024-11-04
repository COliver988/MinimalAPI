Random r = new Random();

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello World!");
app.MapPost("/", () => "success");
app.MapPost("/exception", () => 
{
    if (r.Next(1,3) == 2)
      throw new InvalidOperationException("Sample Exception");
    else
      return "success";
});

app.Run();

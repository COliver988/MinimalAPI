Random r = new Random();

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello World!");
app.MapPost("/", () => "success");
app.MapPost("/exception",async (HttpRequest request) => 
      {
      throw new InvalidOperationException("Exception in webhook");
      });
app.MapPost("/random", async (HttpRequest request) => 
{
    Console.WriteLine($"headers: count = {request.Headers.Count()} [last] = {request.Headers.Last().Key} = {request.Headers.Last().Value}");
    if (r.Next(1,3) == 2)
      throw new InvalidOperationException("Random Sample Exception");
    else
      return "success";
});

app.Run();

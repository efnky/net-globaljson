var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "net-globaljson (global.json SDK pin 9.0.301, Microsoft.NET.Sdk.Web)");

app.Run();

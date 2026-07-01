var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
app.MapGet("/", () => "net-df-private-registry (Dockerfile: runtime base from non-mcr registry, self-contained)");
app.Run();

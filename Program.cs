using RequestInspector.Middlewares;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.UseStaticFiles();
app.UseAPIKeyAuth();
app.UseRequestEcho();
app.Run();
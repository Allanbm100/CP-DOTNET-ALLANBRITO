
using MicroPlay.WebApp.Services;
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews()
       .AddNewtonsoftJson();

builder.Services.AddHttpClient("CatalogApi", c =>
{
    c.BaseAddress = new Uri("http://localhost:5001/");
});

builder.Services.AddHttpClient("PokemonApi", c =>
{
    c.BaseAddress = new Uri("http://localhost:5002/");
});

builder.Services.AddScoped<ApiService>();


var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

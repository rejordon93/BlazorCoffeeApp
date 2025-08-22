using BlazorCoffee.Components;
using BlazorCoffee.Data;
using BlazorCoffee.Models;
using BlazorCoffee.Service;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));


builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<MenuItemService>();

var app = builder.Build();

app.MapGet("/api/auth", async (AuthService services) => await services.GetAuthModelsAsync());
app.MapGet("/api/menuItem", async (MenuItemService menuService) => await menuService.GetMenuItemsAsync());

app.MapPost("/api/auth", async (Auth auth, AuthService services) =>
{
    await services.AddAuthAsync(auth);
    return Results.Ok(auth);
});

app.MapPost("/api/menuItem", async (MenuItem menuItem, MenuItemService menuService) =>
{
    await menuService.AddMenuItemAsync(menuItem);
    return Results.Ok(menuItem);
});

app.MapPut("/api/auth/{id}", async (int id, Auth updatedAuth, AuthService service) =>
{
    var existingAuth = await service.GetAuthByIdAsync(id);
    if (existingAuth is null)
    {
        return Results.NotFound(new { message = $"Auth with id {id} not found." });
    }

    await service.UpdateAuthAsync(existingAuth, updatedAuth);

    return Results.Ok(new
    {
        message = "Auth updated successfully.",
        data = existingAuth
    });
});

app.MapDelete("/api/auth/{id}", async (int id, AuthService service) =>
{
    var existingAuth = await service.GetAuthByIdAsync(id);
    if (existingAuth is null)
    {
        return Results.NotFound(new { message = $"Auth with id {id} not found." });
    }

    await service.DeleteAuthAsync(existingAuth);

    return Results.Ok(new
    {
        message = "Auth deleted successfully.",
        data = existingAuth
    });
});

app.UseHttpsRedirection();
app.UseAntiforgery();
app.UseAntiforgery();
app.MapStaticAssets();


app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();

using MyGarden.Application.DTOs;
using MyGarden.Application.Interfaces;
using MyGarden.Application.Services;
using MyGarden.Components;
using MyGarden.Domain.Interfaces;
using MyGarden.Infrastructure.DataStore;
using MyGarden.Infrastructure.Interfaces;
using MyGarden.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add Razor Components with Server render mode only
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Data store — JSON files in /Data folder; swap JsonDataStore for a SQL implementation later
var dataPath = Path.Combine(builder.Environment.ContentRootPath, "Data");
builder.Services.AddSingleton<IDataStore>(new JsonDataStore(dataPath));

// Repositories
builder.Services.AddScoped<IPlantRepository, PlantRepository>();
builder.Services.AddScoped<IPlantTypeRepository, PlantTypeRepository>();
builder.Services.AddScoped<IWateringLogRepository, WateringLogRepository>();

// Application services
builder.Services.AddScoped<IPlantService, PlantService>();
builder.Services.AddScoped<IPlantTypeService, PlantTypeService>();
builder.Services.AddScoped<IWateringLogService, WateringLogService>();

var app = builder.Build();

// Configure the HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// Seed default plant types on first run
await SeedDataAsync(app);

app.Run();

static async Task SeedDataAsync(WebApplication app)
{
    using var scope = app.Services.CreateScope();
    var plantTypeService = scope.ServiceProvider.GetRequiredService<IPlantTypeService>();
    var existing = await plantTypeService.GetAllPlantTypesAsync();

    if (!existing.Any())
    {
        var defaults = new[]
        {
            new PlantTypeDto { Name = "Vegetable", Description = "Edible vegetables grown for harvest" },
            new PlantTypeDto { Name = "Herb",      Description = "Culinary and medicinal herbs" },
            new PlantTypeDto { Name = "Fruit",     Description = "Fruit-bearing plants and trees" },
            new PlantTypeDto { Name = "Flower",    Description = "Ornamental flowering plants" },
            new PlantTypeDto { Name = "Tree",      Description = "Shade and ornamental trees" },
        };

        foreach (var type in defaults)
            await plantTypeService.AddPlantTypeAsync(type);
    }
}

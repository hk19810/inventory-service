using Inventory.Core;
using Serilog;

Log.Logger = new LoggerConfiguration().WriteTo.Console().CreateLogger();

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<InventoryStore>();

var app = builder.Build();

app.MapGet("/items", (InventoryStore store) => store.All());

app.MapGet("/items/{sku}", (string sku, InventoryStore store) =>
{
    var item = store.Find(sku);
    if (item is null)
    {
        Log.Warning("Unknown SKU {Sku}", sku);
        return Results.NotFound();
    }
    return Results.Ok(item);
});

app.Run();

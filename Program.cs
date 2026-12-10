
using Shipment_Simple.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();


builder.Services.AddSingleton<IShippingCarrier, FastShip>();

builder.Services.AddSingleton<IShippingCarrier, SmartCourier>();

builder.Services.AddSingleton<IShippingCarrier, ZoneExpress>();

builder.Services.AddSingleton<ShippingService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");

    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Shipping}/{action=Quote}/{id?}");


app.Run();

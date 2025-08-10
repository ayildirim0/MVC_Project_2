var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

var app = builder.Build();

app.MapControllerRoute(
    name: "defaul",
    pattern: "{controller=CustomerOrders}/{action=Index}"
    );

app.Run();

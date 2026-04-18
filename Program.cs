var builder = WebApplication.CreateBuilder(args);
//Add services to the container.
//ioC container
builder.Services.AddControllersWithViews();


var app = builder.Build();
//middleware
//app.MapDefaultControllerRoute();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
    );


app.UseStaticFiles();

app.Run();

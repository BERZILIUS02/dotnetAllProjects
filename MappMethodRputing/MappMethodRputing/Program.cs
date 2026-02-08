using Microsoft.Extensions.FileSystemGlobbing.Internal.Patterns;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();

var app = builder.Build();

app.MapControllersRoute(

    nameof :"default",
    PatternBuilder:"{controller=Home}/{action=Index}/{id?}"
    );



//app.Map("/Home", () => "Hello World! berzilius");

app.Run();

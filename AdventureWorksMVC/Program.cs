using AdventureWorks.Business;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add MVC services with Razor view support
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

// Add EF Core DbContext
builder.Services.AddDbContext<CYCLE_STOREEntities>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("CYCLE_STOREEntities")));

// Enable Razor runtime compilation for development
builder.Services.AddRazorPages()
    .AddRazorRuntimeCompilation();

var app = builder.Build();

// Initialize Common helper with service provider
Common.Initialize(app.Services);

// Configure the HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error/Default");
    app.UseHsts();
}
else
{
    app.UseDeveloperExceptionPage();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Default MVC route (matches legacy: {controller}/{action}/{id?})
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Default}/{id?}");

// Error route
app.MapControllerRoute(
    name: "error",
    pattern: "Error/{action=Default}",
    defaults: new { controller = "Error" });

app.Run();

using Lab3._1.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// EF Core with SQLite
builder.Services.AddDbContext<StoreDbContext>(options =>
	options.UseSqlite(builder.Configuration.GetConnectionString("StoreSqlite")));

// Sessions
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
	options.Cookie.Name = ".SportsStore.Session";
	options.IdleTimeout = TimeSpan.FromHours(1);
	options.Cookie.HttpOnly = true;
	options.Cookie.IsEssential = true;
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseRouting();

app.UseSession();
app.UseAuthorization();

// Serve images from project folders with spaces in names
app.UseStaticFiles(new StaticFileOptions
{
	FileProvider = new PhysicalFileProvider(Path.Combine(app.Environment.ContentRootPath, "SKECHERS PRODUCT")),
	RequestPath = "/SKECHERS PRODUCT"
});
app.UseStaticFiles(new StaticFileOptions
{
	FileProvider = new PhysicalFileProvider(Path.Combine(app.Environment.ContentRootPath, "UNDERARMOR SPORTS PRODUCTS")),
	RequestPath = "/UNDERARMOR SPORTS PRODUCTS"
});
app.UseStaticFiles(new StaticFileOptions
{
	FileProvider = new PhysicalFileProvider(Path.Combine(app.Environment.ContentRootPath, "WORLD BALANCE PRODUCT")),
	RequestPath = "/WORLD BALANCE PRODUCT"
});

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Products}/{action=List}/{id?}")
    .WithStaticAssets();

// Ensure database and seed data
using (var scope = app.Services.CreateScope())
{
	var db = scope.ServiceProvider.GetRequiredService<StoreDbContext>();
	SeedData.EnsurePopulated(db);
}


app.Run();

using OnlineBookStoreApp.Filters;
using OnlineBookStoreApp.Repositories;
using OnlineBookStoreApp.Services;

var builder = WebApplication.CreateBuilder(args);

// Add Razor Pages
builder.Services.AddRazorPages();

// Add MVC and global filters
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.AddService<RequestLoggingFilter>();
    options.Filters.AddService<GlobalExceptionFilter>();
});

// Session
builder.Services.AddHttpContextAccessor();
builder.Services.AddSession();

// Repository
builder.Services.AddSingleton<IBookRepository, BookRepository>();

// Services
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ICartService, CartService>();
builder.Services.AddScoped<IAppLogger, FileAppLogger>();

// Filters
builder.Services.AddScoped<RequestLoggingFilter>();
builder.Services.AddScoped<GlobalExceptionFilter>();
builder.Services.AddScoped<CustomAuthenticationFilter>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Books/Error");
}

app.UseStaticFiles();

app.UseRouting();

app.UseSession();

app.UseAuthorization();

// Custom route with route constraint
app.MapControllerRoute(
    name: "bookDetails",
    pattern: "book/details/{id:int}",
    defaults: new { controller = "Books", action = "Details" });

// Custom order route
app.MapControllerRoute(
    name: "orderSummary",
    pattern: "orders/summary",
    defaults: new { controller = "Orders", action = "Summary" });

// Default MVC route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Books}/{action=Index}/{id?}");

// Razor Pages route
app.MapRazorPages();

app.Run();

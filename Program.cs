using Microsoft.EntityFrameworkCore;
using MVCbase.NET.Data;
using MVCbase.NET.Services;

// ============================================
// Program.cs - Application Entry Point
// Replaces PHP's public/index.php
// ============================================
// PHP equivalent:
//   require_once '../config/config.php';   → AddDbContext (line below)
//   require_once '../core/Session.php';    → AddSession()
//   require_once '../core/Router.php';     → MapControllerRoute()
//   require_once '../core/Logger.php';     → AddSingleton<LoggerService>()
//   require_once '../core/Auth.php';       → AddScoped<AuthService>()

var builder = WebApplication.CreateBuilder(args);

// --- Database Configuration (replaces config.php) ---
// PHP: $pdo = new PDO("mysql:host=...;dbname=...", DB_USER, DB_PASS);
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// --- Session Configuration (replaces Session.php) ---
// PHP: Session::start() — called automatically
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// --- HTTP Context Accessor (needed by services to access session) ---
builder.Services.AddHttpContextAccessor();

// --- Custom Services (replaces core/*.php) ---
builder.Services.AddScoped<AuthService>();          // ← Auth.php
builder.Services.AddScoped<NotificationService>();  // ← Notifications.php
builder.Services.AddScoped<RoleService>();           // ← Roles.php
builder.Services.AddSingleton<LoggerService>();      // ← Logger.php

// --- MVC ---
builder.Services.AddControllersWithViews();

var app = builder.Build();

// --- Error Handling (replaces try/catch in index.php) ---
// PHP:
//   try { Router::route(...); }
//   catch (Exception $e) { Logger::logException($e); http_response_code(500); require '500.php'; }
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStatusCodePagesWithReExecute("/Home/Error/{0}");  // 404 handling (replaces Router's 404 logic)

app.UseStaticFiles();  // Serve wwwroot/ files (replaces public/assets/)
app.UseRouting();
app.UseSession();      // Enable sessions (mirrors Session::start())

// --- Routing (replaces Router.php + routes.php) ---
// PHP routes.php defined: '' => HomeController::index, 'user/login' => UserController::login, etc.
// ASP.NET convention routing handles this automatically with {controller}/{action}/{id?}
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

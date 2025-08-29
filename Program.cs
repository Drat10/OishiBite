using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OishiBite.Data;
using OishiBite.Models;
using OishiBite.Services;
using OishiBite.Helper;
using Microsoft.AspNetCore.Http;

var builder = WebApplication.CreateBuilder(args);

// Add DbContext with SQL Server connection
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Configure Identity with custom ApplicationUser and Role
builder.Services.AddIdentity<Users, IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

builder.Services.Configure<IdentityOptions>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
});
// Add Session Support - THIS IS WHAT WAS MISSING
builder.Services.AddDistributedMemoryCache(); // Required for session state
builder.Services.AddSession(options =>
{
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Session timeout
    options.Cookie.Name = "OishiBite.Session";
});

// Add antiforgery and configure header name for AJAX JSON POSTs
builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "RequestVerificationToken";
});
// Add controllers and views
builder.Services.AddControllersWithViews();

// Register HttpContextAccessor if needed (e.g., to access current user in services)
builder.Services.AddHttpContextAccessor();

// Register your custom services
builder.Services.AddScoped<CartService>();
builder.Services.AddScoped<ICartService, CartService>();
builder.Services.AddScoped<IRecommendationService, RecommendationService>();
builder.Services.AddScoped<ITrendingService, TrendingService>();
builder.Services.AddScoped<ICartManager, CartManager>();
builder.Services.AddScoped<IPaymentService, PaymentService>();
builder.Services.AddAutoMapper(typeof(MappingProfile));
builder.Services.AddHttpClient();




var app = builder.Build();

// Apply database migrations on startup
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<ApplicationDbContext>();
    context.Database.Migrate();
}

// Exception handling in non-development environments
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Middleware setup
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();


// Set up the default route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
// Create roles and default users
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = services.GetRequiredService<UserManager<Users>>();
    var roles = new[] { "Admin", "User", "Staff" };

    // Create roles if they don't exist
    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole(role));
        }
    }

    // Create default admin user
    string adminEmail = "admin@321.com";
    string adminPassword = "admin!223wmi";
    string adminFullname = "Adminx";

    var existingAdmin = await userManager.FindByEmailAsync(adminEmail);
    if (existingAdmin == null)
    {
        var adminUser = new Users
        {
            UserName = adminEmail,
            Email = adminEmail,
            FullName = adminFullname
        };
        var adminResult = await userManager.CreateAsync(adminUser, adminPassword);
        if (adminResult.Succeeded)
        {
            await userManager.AddToRoleAsync(adminUser, "Admin");
        }
    }

    // Create default Staff user
    string staffEmail = "staff@321.com";
    string staffPassword = "staff@1234";
    string staffFullname = "StaffUser";

    var existingStaff = await userManager.FindByEmailAsync(staffEmail);
    if (existingStaff == null)
    {
        var staffUser = new Users
        {
            UserName = staffEmail,
            Email = staffEmail,
            FullName = staffFullname
        };
        var staffResult = await userManager.CreateAsync(staffUser, staffPassword);
        if (staffResult.Succeeded)
        {
            await userManager.AddToRoleAsync(staffUser, "Staff");
        }
    }
}

    app.Run();

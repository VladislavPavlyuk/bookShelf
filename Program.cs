using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Bookshelf.Data;
using Bookshelf.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequiredLength = 8;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddAuthentication()
    .AddGoogle(options =>
    {
        options.ClientId = builder.Configuration["Authentication:Google:ClientId"] ?? "";
        options.ClientSecret = builder.Configuration["Authentication:Google:ClientSecret"] ?? "";
    })
    .AddFacebook(options =>
    {
        options.AppId = builder.Configuration["Authentication:Facebook:AppId"] ?? "";
        options.AppSecret = builder.Configuration["Authentication:Facebook:AppSecret"] ?? "";
    })
    .AddOAuth("Amazon", options =>
    {
        options.ClientId = builder.Configuration["Authentication:Amazon:ClientId"] ?? "";
        options.ClientSecret = builder.Configuration["Authentication:Amazon:ClientSecret"] ?? "";
        options.AuthorizationEndpoint = "https://www.amazon.com/ap/oa";
        options.TokenEndpoint = "https://api.amazon.com/auth/o2/token";
        options.CallbackPath = "/signin-amazon";
        options.UserInformationEndpoint = "https://api.amazon.com/user/profile";
    })
    .AddOAuth("Instagram", options =>
    {
        options.ClientId = builder.Configuration["Authentication:Instagram:ClientId"] ?? "";
        options.ClientSecret = builder.Configuration["Authentication:Instagram:ClientSecret"] ?? "";
        options.AuthorizationEndpoint = "https://api.instagram.com/oauth/authorize";
        options.TokenEndpoint = "https://api.instagram.com/oauth/access_token";
        options.CallbackPath = "/signin-instagram";
        options.UserInformationEndpoint = "https://api.instagram.com/v1/users/self";
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("RequireAdministrator", policy => policy.RequireRole("Administrator"));
    options.AddPolicy("RequireUser", policy => policy.RequireRole("User", "Administrator"));
});

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

var app = builder.Build();

// Configure pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapRazorPages();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Seed roles and admin user
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
    
    var roles = new[] { "Administrator", "User" };
    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole(role));
        }
    }
    
    await DbInitializer.SeedAdminUser(userManager, roleManager);
}

app.Run();


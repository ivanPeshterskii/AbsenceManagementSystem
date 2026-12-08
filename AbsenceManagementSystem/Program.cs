
using AbsenceManagementSystem.Common.RoleConstraints;
using AbsenceManagementSystem.Data;
using AbsenceManagementSystem.Models;
using AbsenceManagementSystem.Services;
using AbsenceManagementSystem.Services.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

///<summary>
///Create connection string and if not found throws an exception
///Add connection string to the DbContext
///</summary>

var connectionString =
    builder.Configuration.GetConnectionString(
        "DefaultConnection")
    ?? throw new InvalidOperationException(
        "Connection string 'DefaultConnection' not found!");

// Existing SQL Server database
builder.Services.AddDbContext<AbsenceDbContext>(options =>
    options.UseSqlServer(connectionString));

// ASP.NET Core Identity
builder.Services
    .AddDefaultIdentity<ApplicationUser>(options =>
    {
        // Development configuration without email sender.
        options.SignIn.RequireConfirmedAccount = false;
        options.User.RequireUniqueEmail = true;

        options.Password.RequiredLength = 8;
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireNonAlphanumeric = true;

        options.Lockout.AllowedForNewUsers = true;
        options.Lockout.MaxFailedAccessAttempts = 5;

        options.Lockout.DefaultLockoutTimeSpan =
            TimeSpan.FromMinutes(5);

    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<AbsenceDbContext>();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Identity/Account/Login";

    options.AccessDeniedPath = "/Identity/Account/AccessDenied";

    options.Cookie.HttpOnly = true;

    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;

    options.ExpireTimeSpan = TimeSpan.FromHours(8);

    options.SlidingExpiration = true;
});

// Checks the user's relevance for the session
builder.Services
    .Configure<SecurityStampValidatorOptions>(options =>
    {
        options.ValidationInterval = TimeSpan.Zero;
    });

// MVC and Identity Razor Pages
builder.Services.AddControllersWithViews(options =>
{
    options.Filters
        .Add(new Microsoft.AspNetCore.Mvc.AutoValidateAntiforgeryTokenAttribute());
});

builder.Services.AddRazorPages();

// Existing application services
builder.Services.AddScoped<IAbsenceService, AbsenceService>();
builder.Services.AddScoped<IChildService, ChildService>();
builder.Services.AddScoped<IGroupService, GroupService>();
builder.Services.AddScoped<ITeacherService, TeacherService>();
builder.Services.AddScoped<IUserAdministrationService, UserAdministrationService>();

// Authorization builder
builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy =
        new AuthorizationPolicyBuilder()
            .RequireAuthenticatedUser()
            .Build();

    options.AddPolicy(
        PolicyConstraint.StaffAccess,
        policy => policy
            .RequireAuthenticatedUser()
            .RequireRole(
                RoleConstraint.Teacher,
                RoleConstraint.Director,
                RoleConstraint.Administrator));

    options.AddPolicy(
        PolicyConstraint.ManagementAccess,
        policy => policy
            .RequireAuthenticatedUser()
            .RequireRole(
                RoleConstraint.Director,
                RoleConstraint.Administrator));

    options.AddPolicy(
        PolicyConstraint.AdministratorAccess,
        policy => policy
            .RequireAuthenticatedUser()
            .RequireRole(
                RoleConstraint.Administrator));
});

var app = builder.Build();

// Database initialization
{
    using var scope = app.Services.CreateScope();

    var context = scope.ServiceProvider
        .GetRequiredService<AbsenceDbContext>();

    await DbSeeder.SeedAsync(context);
}

// Seed Identity roles
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider
        .GetRequiredService<RoleManager<IdentityRole>>();

    var userManager = scope.ServiceProvider
        .GetRequiredService<UserManager<ApplicationUser>>();

    await IdentityDataSeeder.SeedRolesAsync(roleManager);

    await IdentityDataSeeder.SeedAdministratorAsync(
        userManager,
        app.Configuration);


}

// Error handling
app.UseExceptionHandler("/Home/Error");
app.UseStatusCodePagesWithReExecute("/Home/Status", "?code={0}");
if (!app.Environment.IsDevelopment())
{
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Authentication must be before Authorization
app.UseAuthentication();
app.UseAuthorization();

// Identity Razor Pages
app.MapRazorPages();

// Existing Areas routes
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

// Existing MVC routes
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapFallback(() => Results.NotFound()).AllowAnonymous();

app.Run();

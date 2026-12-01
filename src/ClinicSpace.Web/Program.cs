using ClinicSpace.Infrastructure.Email;
using ClinicSpace.Core.Entities;
using ClinicSpace.Infrastructure;
using ClinicSpace.Infrastructure.Data;
using ClinicSpace.Infrastructure.Data.Seeding;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(options =>
{
    // Every POST must carry a valid anti-forgery token 
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
});

builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.Configure<EmailOptions>(builder.Configuration.GetSection("Email"));

// A relative pickup folder means "inside the Web project folder", e.g. src/ClinicSpace.Web/emails
builder.Services.PostConfigure<EmailOptions>(options =>
{
    if (!Path.IsPathRooted(options.PickupDirectory))
        options.PickupDirectory = Path.Combine(builder.Environment.ContentRootPath, options.PickupDirectory);
});

builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
        options.Cookie.Name = "ClinicSpace.Auth";
        options.Cookie.HttpOnly = true;                       // JavaScript can't read the cookie
        options.Cookie.SameSite = SameSiteMode.Strict;
        options.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
            ? CookieSecurePolicy.SameAsRequest
            : CookieSecurePolicy.Always;                      // HTTPS-only outside development
    });

builder.Services.AddAuthorization(options =>
{
    // Every page requires sign-in unless it's marked [AllowAnonymous]
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
});

var app = builder.Build();

// Development only: create/update the database and load the test data
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<ClinicSpaceDbContext>();
    var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

    await DbSeeder.SeedAsync(db, hasher, logger);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Show a friendly page for 404 / 403 etc. instead of a blank browser error
app.UseStatusCodePagesWithReExecute("/Home/StatusCode/{0}");

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();   // reads the cookie and works out who the user is
app.UseAuthorization();    // checks whether they're allowed to see the page

app.MapStaticAssets().AllowAnonymous();   // CSS/JS must load on the login page

app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();

public partial class Program { }
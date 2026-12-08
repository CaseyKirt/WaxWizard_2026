using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.EntityFrameworkCore;
using WaxWizard.Data;
using WaxWizard.Interfaces;
using WaxWizard.Models;
using WaxWizard.Repository;
using System.Web;
using WaxWizard.Controllers;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/identity/FWAccount/Login";
    options.AccessDeniedPath = "/identity/FWAccount/AccessDenied";
 
    
});

builder.Services.AddRazorPages(options =>
{
    options.Conventions.AddAreaPageRoute("Identity", "/Login", "/identity/FWAccount/Login");
});


builder.Services.AddRazorPages()
        .AddRazorPagesOptions(options => { options.RootDirectory = "/SkiAreas"; });

builder.Services.Configure<RazorViewEngineOptions>(options =>
{
    options.PageViewLocationFormats.Add("/Views/Shared/{0}" + RazorViewEngine.ViewExtension);
});

builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();


builder.Services.AddScoped<IReportingRepository, ReportingRepository>();
builder.Services.AddScoped<ISkiAreaRepository, SkiAreaRepository>();
builder.Services.AddScoped<ISkiEventRepository, SkiEventRepository>();
builder.Services.AddScoped<IEventList7DayRepository, EventList7DayRepository>();
builder.Services.AddScoped<IWaxRecommendationResultsRepository, WaxResultsRepository>();
builder.Services.AddScoped<IWizardRepository, WizardRepository>();
builder.Services.AddScoped<IResultsCache, ResultsCacheRepository>();
builder.Services.AddScoped<ISimulationRespository, SimulationRepository>();
builder.Services.AddScoped<ISkiShopRepository, SkiShopRepository> ();
builder.Services.AddScoped<IQRCodeRepository,  QRCodeRepository>();

// Built-in OpenAPI document (replaces Swashbuckle). Served at /openapi/v1.json in development.
builder.Services.AddOpenApi();


var app = builder.Build();


// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
//    app.UseMigrationsEndPoint();
//}
//else
//{
//    app.UseExceptionHandler("/Error/Error");
//    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
//    app.UseHsts();
//}

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage(); // Shows detailed error information during development
    //app.UseExceptionHandler("/Error/500");
    //app.UseExceptionHandler("/Error/400");
    //app.UseStatusCodePagesWithReExecute("/Error/{0}");
}
else
{
   //Use custom error handling middleware in production
    app.UseExceptionHandler("/Error/500");
    app.UseExceptionHandler("/Error/400");
    app.UseStatusCodePagesWithReExecute("/Error/{0}");
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}


app.UseHttpsRedirection();

app.UseStaticFiles();

// Account sign-up is off unless the setting Registration:Enabled is true
// (on the server: environment variable Registration__Enabled=true). Every admin is a
// full admin, so leaving it open would let anyone create one. This covers both our
// FWAccount pages and ASP.NET Core Identity's built-in /Identity/Account pages.
var registrationEnabled = app.Configuration.GetValue<bool>("Registration:Enabled");
app.Use(async (context, next) =>
{
    var path = context.Request.Path.Value ?? "";
    if (!registrationEnabled
        && path.StartsWith("/Identity/", StringComparison.OrdinalIgnoreCase)
        && path.Contains("/Register", StringComparison.OrdinalIgnoreCase))
    {
        context.Response.StatusCode = StatusCodes.Status404NotFound;
        return;
    }
    await next();
});

app.UseRouting();

app.UseAuthorization();


// The admin sections open on their list page, so /SkiAreas works without /Index.
// (The default route below fills in the wizard's start page as the action, which
// these controllers don't have.)
app.MapControllerRoute(
    name: "admin-lists",
    pattern: "{controller:regex(^(SkiAreas|SkiShop|SkiEvents)$)}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
   // pattern: "{controller=SkiAreas}/{action=Index}/{id?}");
   //pattern: "{controller=Wizard}/{action=EventList}");
   pattern: "{controller=Wizard}/{action=RenderCustomWaxReccomendationInput}");
app.MapRazorPages();


app.Run();
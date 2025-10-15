using System.Globalization;
using MVCApp;
using MVCApp.Extensions;

// currency locally Indonesia

var cultureInfo = new CultureInfo("id-ID");

CultureInfo.DefaultThreadCurrentCulture = cultureInfo;
CultureInfo.DefaultThreadCurrentUICulture = cultureInfo;

// --------------------------------------------------------------------

var builder = WebApplication.CreateBuilder(args);

builder.AddCorsPolicy()
       .AddObservability()
       .AddDatabase()
       .AddServiceIntegrationSupports()
       .AddApplicationServices()
       .AddAuthenticationServices();

if (builder.Environment.IsEnvironment("QA"))
{
    builder.AddMemoryRepositoryServices();
}
else
{
    builder.AddSqlRepositoryServices();
}

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    await app.ApplyMigrationsAsync();
}

// --------------------------------------------------------------------

app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

await app.RunAsync();

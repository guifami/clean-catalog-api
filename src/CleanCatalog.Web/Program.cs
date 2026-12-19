using CleanCatalog.Application;
using CleanCatalog.Infrastructure;
using CleanCatalog.Web;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration)
    .AddSingleton<ProductImages>();
builder.Services
    .AddIdentity<IdentityUser, IdentityRole>()
    .AddCatalogStores();
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
});
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
    options.ModelBindingMessageProvider.SetValueMustNotBeNullAccessor(_ => "Preencha este campo.");
    options.ModelBindingMessageProvider.SetAttemptedValueIsInvalidAccessor(
        (value, field) => $"\"{value}\" não serve para {field}.");
});

var app = builder.Build();

await app.Services.InitializeCatalogAsync();

app.UseExceptionHandler("/Home/Error");
app.UseStatusCodePagesWithReExecute("/Home/Error", "?code={0}");
app.UseRequestLocalization(options =>
{
    options.SetDefaultCulture("pt-BR");
    options.RequestCultureProviders.Clear();
});
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapDefaultControllerRoute();
app.MapHealthChecks("/health");

await app.RunAsync();

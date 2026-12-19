using CleanCatalog.Api;
using CleanCatalog.Api.Tokens;
using CleanCatalog.Application;
using CleanCatalog.Infrastructure;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);
var jwt = new JwtSettings(
    builder.Configuration["Jwt:Secret"] ?? throw new InvalidOperationException("The setting 'Jwt:Secret' is missing"));

builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration)
    .AddSingleton(jwt)
    .AddSingleton(TimeProvider.System)
    .AddSingleton<TokenIssuer>()
    .AddProblemDetails()
    .AddExceptionHandler<DomainExceptionHandler>();

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        // Keeps the claims with the names that the token has.
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = JwtSettings.Issuer,
            ValidAudience = JwtSettings.Issuer,
            IssuerSigningKey = jwt.Key,
            RoleClaimType = TokenIssuer.RoleClaim,
            ClockSkew = TimeSpan.Zero,
        };
    });
builder.Services
    .AddIdentityCore<IdentityUser>()
    .AddRoles<IdentityRole>()
    .AddSignInManager()
    .AddCatalogStores();

builder.Services.AddControllers();
builder.Services.AddSwaggerGen(options =>
{
    options.IncludeXmlComments(typeof(Program).Assembly);
    options.AddSecurityDefinition("bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        Description = "Cole aqui o token que o login devolve.",
    });
    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("bearer", document)] = [],
    });
});

var app = builder.Build();

await app.Services.InitializeCatalogAsync();

app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseSwagger();
app.UseSwaggerUI(options => options.RoutePrefix = string.Empty);
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapHealthChecks("/health");

await app.RunAsync();

using IdentityServer.Data;
using IdentityServer.Data.Seeders;
using IdentityServer.Helpers;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));


builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddControllersWithViews();

builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("JwtSettings"));
var secretKey = builder.Configuration.GetSection("JwtSettings")["SecretKey"];



//OpenIddict configuration

builder.Services.AddOpenIddict(builder =>
{
    builder.AddServer(serverBuilder =>
    {
        serverBuilder
        .AllowAuthorizationCodeFlow()
        .AllowClientCredentialsFlow()
        .AllowRefreshTokenFlow()
        .SetTokenEndpointUris("/connect/token")
        .SetAuthorizationEndpointUris("/connect/authorize")
        .SetConfigurationEndpointUris("/.well-known/openid-configuration")
        .AddDevelopmentEncryptionCertificate()
        .AddDevelopmentSigningCertificate()
        .UseAspNetCore()
        .EnableAuthorizationEndpointPassthrough();
        


    }).AddCore(coreBuilder =>
    {
        coreBuilder.UseEntityFrameworkCore()
        .UseDbContext<ApplicationDbContext>();

    }).AddValidation(validationBuilder =>
    {
        validationBuilder.UseLocalServer();
        validationBuilder.AddSigningKey(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey!)));
    });
});


builder.Services.AddCors(builder =>
{
    builder.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials()
              .WithOrigins("https://localhost:7178");    
    });
});
//End OpenIddict configuration

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        await IdentityServer.Data.Seeders.OpenIddictSeeder.Initialize(services);
        context.Database.Migrate();
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while seeding the database.");
    }
}
if (app.Environment.IsDevelopment())
{
    var scope = app.Services.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await scope.ServiceProvider.Initialize();
    await context.Database.MigrateAsync();

}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
app.Use(async (context, next) =>
{
    context.Response.Headers.Remove("X-Frame-Options");
    context.Response.Headers.Add("X-Frame-Options", "ALLOW-FROM https://localhost:7178/");
    await next();
});


app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseCors();

app.UseAuthentication();
app.UseAuthorization();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();

app.Run();

using Microsoft.Extensions.DependencyInjection;
using OpenIddict.Abstractions;
using OpenIddict.Core;
using OpenIddict.EntityFrameworkCore.Models;
using System;
using System.Threading.Tasks;

namespace IdentityServer.Data.Seeders
{
    public static class OpenIddictSeeder
    {
        public static async Task Initialize(this IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var services = scope.ServiceProvider;

            var appManager = scope.ServiceProvider.GetRequiredService<OpenIddictApplicationManager<OpenIddictEntityFrameworkCoreApplication>>();
            var scopeManager = scope.ServiceProvider.GetRequiredService<OpenIddictScopeManager<OpenIddictEntityFrameworkCoreScope>>();

            async Task CreateScopeIfNotExists(string name, string displayName)
            {
                if (await scopeManager.FindByNameAsync(name) is null)
                {
                    await scopeManager.CreateAsync(new OpenIddictScopeDescriptor
                    {
                        Name = name,
                        DisplayName = displayName,
                        Resources = { "BlazorUI" }
                    });
                }
            }

            await CreateScopeIfNotExists("API_first.read", "API First Read");
            await CreateScopeIfNotExists("API_first.write", "API First Write");
            await CreateScopeIfNotExists("API_second.read", "API Second Read");
            await CreateScopeIfNotExists("API_second.write", "API Second Write");


            if (await appManager.FindByClientIdAsync("BlazorUI") is null)
            {
                await appManager.CreateAsync(new OpenIddictApplicationDescriptor
                {
                    ClientId = "BlazorUI",
                    ClientType = OpenIddictConstants.ClientTypes.Public,
                    DisplayName = "Blazor UI Client",
                    RedirectUris =
                {
                    new Uri("https://localhost:7178/authentication/logout-callback"),
                    new Uri("https://localhost:7178/authentication/login"),
                    new Uri("https://localhost:7178/authentication/login-callback"),
                    new Uri("https://localhost:7178/connect/token")
                },
                    PostLogoutRedirectUris =
                {
                    new Uri("https://localhost:7178/authentication/logout-callback"),
                    new Uri("https://localhost:7178/authentication/login"),
                    new Uri("https://localhost:7178/authentication/login-callback"),

                },
                    Permissions =
        {
            OpenIddictConstants.Permissions.Endpoints.Authorization,
            OpenIddictConstants.Permissions.Endpoints.Token,
            OpenIddictConstants.Permissions.GrantTypes.AuthorizationCode,
            OpenIddictConstants.Permissions.ResponseTypes.Code,
            OpenIddictConstants.Permissions.Prefixes.Scope + "openid",
            "API_first.read",
            "API_first.write",
            "API_second.read",
            "API_second.write"
        }
                });
            }

        }
    }
}

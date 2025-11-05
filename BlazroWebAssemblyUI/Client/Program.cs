using BlazroWebAssemblyUI.Client;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Authentication;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using System.Net.Http;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// ----------------- OIDC Authentication -----------------
builder.Services.AddOidcAuthentication(options =>
{
    builder.Configuration.Bind("Oidc", options.ProviderOptions);
    options.ProviderOptions.Authority = "https://localhost:7176";
    options.ProviderOptions.ClientId = "BlazorUI";
    options.ProviderOptions.ResponseType = "code";

    options.ProviderOptions.DefaultScopes.Clear();
    options.ProviderOptions.DefaultScopes.Add("openid");
    options.AuthenticationPaths.LogInPath = "/authentication/login";
    //options.ProviderOptions.DefaultScopes.Add("profile");
    //options.ProviderOptions.DefaultScopes.Add("email");

    // API scopes
    //options.ProviderOptions.DefaultScopes.Add("API_first.read");
    //options.ProviderOptions.DefaultScopes.Add("API_first.write");
    //options.ProviderOptions.DefaultScopes.Add("API_second.read");
    //options.ProviderOptions.DefaultScopes.Add("API_second.write");

    // Callback paths
    options.AuthenticationPaths.LogInCallbackPath = "/authentication/login-callback";
    options.AuthenticationPaths.LogInPath = "/authentication/login";
    options.AuthenticationPaths.LogOutCallbackPath = "/authentication/logout-callback";
});

// ----------------- HttpClient ? ??????? ??? API -----------------
builder.Services.AddHttpClient("API_client", client =>
{
    client.BaseAddress = new Uri(builder.HostEnvironment.BaseAddress);
});
builder.Services.AddAuthorizationCore();
builder.Services.AddScoped(sp =>
    sp.GetRequiredService<IHttpClientFactory>().CreateClient("API_client")
);

await builder.Build().RunAsync();

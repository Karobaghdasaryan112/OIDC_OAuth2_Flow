using Microsoft.AspNetCore.Components.WebAssembly.Authentication;
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddRazorPages();
builder.Services.AddOidcAuthentication(options =>
{
    options.ProviderOptions.Authority = "https://localhost:7176"; 
    options.ProviderOptions.ClientId = "BlazorUI";
    options.ProviderOptions.ResponseType = "code";
    options.ProviderOptions.DefaultScopes.Add("openid");
    options.ProviderOptions.DefaultScopes.Add("profile");
    options.ProviderOptions.DefaultScopes.Add("API_first.read");
    options.ProviderOptions.DefaultScopes.Add("API_first.write");
    options.ProviderOptions.DefaultScopes.Add("API_second.read");
    options.ProviderOptions.DefaultScopes.Add("API_second.write");

    // ????????? ????????? ???? (???????????)
    options.AuthenticationPaths.LogInCallbackPath = "/authentication/login-callback";
    options.AuthenticationPaths.LogOutCallbackPath = "/authentication/logout-callback";
    options.AuthenticationPaths.LogInFailedPath = "/authentication/login-failed";
});

// ???? ??????????? HttpClient ??? API
builder.Services.AddHttpClient("API_client", client =>
{
});

// ?????? ? HttpClient ? ???????
builder.Services.AddScoped(sp => sp.GetRequiredService<IHttpClientFactory>().CreateClient("API_client"));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
}
else
{
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseBlazorFrameworkFiles();
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.UseRouting();

app.MapRazorPages();
app.MapControllers();
app.MapFallbackToFile("index.html");

app.Run();

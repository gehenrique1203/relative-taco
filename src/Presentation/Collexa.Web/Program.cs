using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.AspNetCore.Components.Authorization;
using Collexa.Web.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

// Configure HttpClient to communicate with the API
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri("http://localhost:5000") });

// Add Blazor's authorization services
builder.Services.AddAuthorizationCore();

// Register our custom services for authentication and local storage
builder.Services.AddScoped<LocalStorageService>();
builder.Services.AddScoped<AuthenticationStateProvider, CustomAuthStateProvider>();

await builder.Build().RunAsync();

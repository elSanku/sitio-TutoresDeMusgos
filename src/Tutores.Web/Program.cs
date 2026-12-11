using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Tutores.Web;
//INI SPEC-002
using Tutores.Web.Services;
//FIN SPEC-002

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
//INI SPEC-002
builder.Services.AddScoped<CatalogService>();
//FIN SPEC-002

await builder.Build().RunAsync();

using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Tutores.Web;
//INI SPEC-002
using Tutores.Web.Services;
//FIN SPEC-002
//INI SPEC-003
using Tutores.Web.Infrastructure;
//FIN SPEC-003

//INI SPEC-006
using Microsoft.Extensions.Configuration;
using Tutores.Domain.Configuration;
//FIN SPEC-006

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

//INI SPEC-006
var defaults = new SiteConfig();
var configuredSection = builder.Configuration.GetSection("SiteConfig");
var siteConfig = new SiteConfig
{
    BrandName = string.IsNullOrWhiteSpace(configuredSection["BrandName"]) ? defaults.BrandName : configuredSection["BrandName"]!,
    WhatsAppNumber = string.IsNullOrWhiteSpace(configuredSection["WhatsAppNumber"]) ? defaults.WhatsAppNumber : configuredSection["WhatsAppNumber"]!,
    InstagramHandle = string.IsNullOrWhiteSpace(configuredSection["InstagramHandle"]) ? defaults.InstagramHandle : configuredSection["InstagramHandle"]!,
    SiteBaseUrl = string.IsNullOrWhiteSpace(configuredSection["SiteBaseUrl"]) ? defaults.SiteBaseUrl : configuredSection["SiteBaseUrl"]!
};
builder.Services.AddSingleton(siteConfig);
//FIN SPEC-006

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
//INI SPEC-002
builder.Services.AddScoped<CatalogService>();
//FIN SPEC-002
//INI SPEC-003
builder.Services.AddScoped<ICartStorage, LocalStorageCartAdapter>();
builder.Services.AddScoped<ICheckoutGateway, WhatsAppCheckoutGateway>();
builder.Services.AddScoped<CartStateService>();
//FIN SPEC-003
//INI SPEC-009
builder.Services.AddScoped<CartJsInterop>();
//FIN SPEC-009
//INI SPEC-004
builder.Services.AddScoped<IContactGateway, NetlifyContactGateway>();
//FIN SPEC-004

await builder.Build().RunAsync();

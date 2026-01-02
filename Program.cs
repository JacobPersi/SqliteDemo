using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using SqliteDemo;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

SqliteDemo.DataServices.ServiceHelper.AddDataServices(builder.Services);

var host = builder.Build();

await SqliteDemo.DataServices.ServiceHelper.InitializeDatabaseAsync(host);

await host.RunAsync();

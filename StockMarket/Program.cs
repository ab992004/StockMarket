using Entities;
using Microsoft.EntityFrameworkCore;
using Repositories;
using RepositroyContracts;
using Serilog;
using ServiceContracts;
using ServiceContracts.FinnhubServiceContracts;
using ServiceContracts.StocksServiceContracts;
using Services;
using Services.StocksService;
using StockMarket;
using StockMarket.Hubs;
using StockMarket.Middleware;
var builder = WebApplication.CreateBuilder(args);
builder.Host.UseSerilog((context, services, configuration) =>
{
  configuration.ReadFrom.Configuration(context.Configuration).ReadFrom.Services(services);
});
#region Services
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<IFinnhubGetCompanyProfileService, FinnhubGetCompanyProfileService>();
builder.Services.AddScoped<IFinnhubGetStockPriceQuoteService, FinnhubGetStockPriceQuoteService>();
builder.Services.AddScoped<IFinnhubGetStocksService, FinnhubGetStocksService>();
builder.Services.AddScoped<IFinnhubSearchStocksService, FinnhubSearchStocksService>();
builder.Services.AddScoped<IStocksBuyOrderService, StocksBuyOrderService>();
builder.Services.AddScoped<IStocksSellOrderService, StocksSellOrderService>();
builder.Services.AddScoped<IFinnhubRepository, FinnhubRepository>();
builder.Services.AddScoped<IStocksRepository, StocksRepository>();
builder.Services.AddHttpClient();
builder.Services.Configure<TradingOptions>(builder.Configuration.GetSection(nameof(TradingOptions)));
builder.Services.AddDbContext<StockMarketDbContext>(options =>
{
  options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

// SignalR + the service that relays Finnhub trades to the hub
builder.Services.AddSignalR();
builder.Services.AddSingleton<FinnhubStreamService>();
builder.Services.AddHostedService(sp => sp.GetRequiredService<FinnhubStreamService>());
#endregion

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
  app.UseDeveloperExceptionPage();
}
else
{
  app.UseExceptionHandler("/error");
  app.UseExceptionHandlingMiddleware();

}
if (!app.Environment.IsEnvironment("Test"))
  Rotativa.AspNetCore.RotativaConfiguration.Setup("wwwroot", wkhtmltopdfRelativePath: "Rotativa");


app.UseStaticFiles();
app.UseRouting();
app.MapControllers();
app.MapHub<StockHub>("/stockHub");

app.Run();

public partial class Program { }
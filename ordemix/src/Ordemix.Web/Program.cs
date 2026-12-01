using Ordemix.Application.Basics;
using Ordemix.Application.Identity;
using Ordemix.Application.Indicators;
using Ordemix.Application.ProductEngineering;
using Ordemix.Application.ProductionExecution;
using Ordemix.Application.ProductionOrders;
using Ordemix.Infrastructure.DependencyInjection;
using Ordemix.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOrdemixInfrastructure(builder.Configuration);
builder.Services.AddScoped<AuthLinkService>();
builder.Services.AddScoped<ItemLinkService>();
builder.Services.AddScoped<ProductionLineLinkService>();
builder.Services.AddScoped<ProductionResourceLinkService>();
builder.Services.AddScoped<ProductionOrderLinkService>();
builder.Services.AddScoped<ProductionExecutionLinkService>();
builder.Services.AddScoped<ProductionOverviewLinkService>();
builder.Services.AddScoped<ProductStructureLinkService>();
builder.Services.AddControllers();
builder.Services.AddRazorPages(options =>
{
    options.Conventions.AllowAnonymousToPage("/SignIn");
});
builder.Services.Configure<Microsoft.AspNetCore.Mvc.ApiBehaviorOptions>(options =>
{
    options.SuppressModelStateInvalidFilter = true;
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    await using var scope = app.Services.CreateAsyncScope();
    await DevelopmentSeed.ApplyAsync(scope.ServiceProvider);
}

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapRazorPages();
app.Run();

public partial class Program;

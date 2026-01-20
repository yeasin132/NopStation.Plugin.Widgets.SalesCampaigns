using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Nop.Core.Infrastructure;
using NopStation.Plugin.Widgets.SalesCampaigns.Services;

namespace NopStation.Plugin.Widgets.SalesCampaigns.Infrastructure;

/// <summary>
/// Represents object for the configuring services on application startup
/// </summary>
public class NopStartup : INopStartup
{
    /// <summary>
    /// Add and configure any of the middleware
    /// </summary>
    /// <param name="services">Collection of service descriptors</param>
    /// <param name="configuration">Configuration of the application</param>
    public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        // Register services
        services.AddScoped<ICampaignService, CampaignService>();
        services.AddScoped<IConditionEvaluationService, ConditionEvaluationService>();
        services.AddScoped<IPriceCalculationService, PriceCalculationService>();
        services.AddScoped<ICampaignScheduleService, CampaignScheduleService>();
        services.AddScoped<ICampaignPreviewService, CampaignPreviewService>();
        services.AddScoped<ICampaignProductSyncService, CampaignProductSyncService>();
        services.AddScoped<IPluginIntegrationService, PluginIntegrationService>();
        services.AddScoped<CampaignPriceApplicationTask>();

        // Register view location expander
        services.Configure<RazorViewEngineOptions>(options =>
        {
            options.ViewLocationExpanders.Add(new ViewLocationExpander());
        });
    }

    /// <summary>
    /// Configure the using of added middleware
    /// </summary>
    /// <param name="application">Builder for configuring an application's request pipeline</param>
    public void Configure(IApplicationBuilder application)
    {
    }

    /// <summary>
    /// Gets order of this startup configuration implementation
    /// </summary>
    public int Order => 3000;
}

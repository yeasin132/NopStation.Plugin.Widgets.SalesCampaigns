using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Nop.Core;
using Nop.Services.Configuration;
using Nop.Services.Localization;
using Nop.Services.Messages;
using Nop.Services.Security;
using Nop.Web.Framework;
using Nop.Web.Framework.Controllers;
using Nop.Web.Framework.Mvc.Filters;
using NopStation.Plugin.Widgets.SalesCampaigns.Infrastructure;
using NopStation.Plugin.Widgets.SalesCampaigns.Models;

namespace NopStation.Plugin.Widgets.SalesCampaigns.Controllers;

[Area(AreaNames.ADMIN)]
[AuthorizeAdmin]
[AutoValidateAntiforgeryToken]
public class SalesCampaignsController : BasePluginController
{
    private readonly ILocalizationService _localizationService;
    private readonly INotificationService _notificationService;
    private readonly IPermissionService _permissionService;
    private readonly ISettingService _settingService;
    private readonly IStoreContext _storeContext;

    public SalesCampaignsController(
        ILocalizationService localizationService,
        INotificationService notificationService,
        IPermissionService permissionService,
        ISettingService settingService,
        IStoreContext storeContext)
    {
        _localizationService = localizationService;
        _notificationService = notificationService;
        _permissionService = permissionService;
        _settingService = settingService;
        _storeContext = storeContext;
    }

    [AuthorizeAdmin]
    public async Task<IActionResult> Configure()
    {
        var storeScope = await _storeContext.GetActiveStoreScopeConfigurationAsync();
        var settings = await _settingService.LoadSettingAsync<SalesCampaignsSettings>(storeScope);

        var model = new ConfigurationModel
        {
            Enabled = settings.Enabled,
            ScheduledTaskFrequencyMinutes = settings.ScheduledTaskFrequencyMinutes,
            ShowCountdownTimer = settings.ShowCountdownTimer,
            CountdownTimerBackgroundColor = settings.CountdownTimerBackgroundColor,
            CountdownTimerTextColor = settings.CountdownTimerTextColor,
            CountdownTimerFormat = settings.CountdownTimerFormat,
            EnableLogging = settings.EnableLogging,
            AutoAddToMegaMenu = settings.AutoAddToMegaMenu,
            ShowSaleBadge = settings.ShowSaleBadge
        };

        return View("~/Plugins/NopStation.Widgets.SalesCampaigns/Views/Configure.cshtml", model);
    }

    [HttpPost]
    [CheckPermission(StandardPermission.Configuration.MANAGE_PLUGINS)]
    public async Task<IActionResult> Configure(ConfigurationModel model)
    {
        if (!ModelState.IsValid)
            return await Configure();

        var storeScope = await _storeContext.GetActiveStoreScopeConfigurationAsync();
        var settings = await _settingService.LoadSettingAsync<SalesCampaignsSettings>(storeScope);

        settings.Enabled = model.Enabled;
        settings.ScheduledTaskFrequencyMinutes = model.ScheduledTaskFrequencyMinutes;
        settings.ShowCountdownTimer = model.ShowCountdownTimer;
        settings.CountdownTimerBackgroundColor = model.CountdownTimerBackgroundColor;
        settings.CountdownTimerTextColor = model.CountdownTimerTextColor;
        settings.CountdownTimerFormat = model.CountdownTimerFormat;
        settings.EnableLogging = model.EnableLogging;
        settings.AutoAddToMegaMenu = model.AutoAddToMegaMenu;
        settings.ShowSaleBadge = model.ShowSaleBadge;

        await _settingService.SaveSettingAsync(settings, storeScope);
        await _settingService.ClearCacheAsync();

        _notificationService.SuccessNotification(
            await _localizationService.GetResourceAsync("Plugins.NopStation.Widgets.SalesCampaigns.Configuration.Updated"));

        return await Configure();
    }
}

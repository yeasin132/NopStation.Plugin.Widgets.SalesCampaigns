# Installation and Troubleshooting Guide

## ?? Installation Steps

### Prerequisites
- nopCommerce 4.60 - 4.90 installed and running
- SQL Server database
- .NET 9.0 runtime
- Admin access to nopCommerce

### Step 1: Deploy Plugin Files
1. Copy the entire plugin folder to: `{nopCommerce Root}/Plugins/`
2. The folder should be named: `NopStation.Widgets.SalesCampaigns`
3. Ensure the following structure exists:
   ```
   /Plugins/NopStation.Widgets.SalesCampaigns/
   ??? NopStation.Plugin.Widgets.SalesCampaigns.dll
   ??? plugin.json
   ??? Views/
   ??? [other plugin files]
   ```

### Step 2: Restart Application
1. Stop the nopCommerce application (IIS, Kestrel, or Visual Studio)
2. Delete `Plugins/bin` folder if it exists
3. Delete `Plugins/Uploaded` folder if it exists
4. Start the nopCommerce application

### Step 3: Install Plugin
1. Navigate to: **Admin ? Configuration ? Local Plugins**
2. Find "Sales Campaigns" in the list
3. Click the "Install" button
4. Wait for the installation to complete
5. You should see a success message

### Step 4: Configure Plugin
1. After installation, click the "Configure" button
2. Configure the following settings:
   - **Enabled**: Check to enable the plugin
   - **Scheduled Task Frequency**: Set frequency in minutes (default: 5)
   - **Show Countdown Timer**: Enable/disable countdown timers
   - **Timer Colors**: Set background and text colors
   - **Timer Format**: Customize the timer display format
   - **Enable Logging**: Enable for debugging
3. Click "Save"

### Step 5: Verify Installation
1. Navigate to: **Admin ? Configuration ? Schedule Tasks**
2. Verify that "Sales Campaigns - Apply/Rollback Prices" task exists
3. Navigate to: **Admin ? Sales Campaigns** (in Configuration menu)
4. You should see the Campaign List page

---

## ?? Troubleshooting Common Issues

### Issue 1: "Error 404. The requested page (/Admin/Plugin/null) was not found"

**Cause**: The `GetConfigurationPageUrl()` method is returning null or invalid URL.

**Solution**:
1. Ensure the plugin DLL is properly copied to the Plugins folder
2. Restart the application pool/application
3. Clear browser cache
4. Check that `SalesCampaignsController.cs` exists and has `[Area(AreaNames.ADMIN)]` attribute
5. Verify RouteProvider.cs is properly configured

**Fixed in Latest Version**: The `GetConfigurationPageUrl()` now uses direct URL instead of route helper:
```csharp
public override string GetConfigurationPageUrl()
{
    return $"{_webHelper.GetStoreLocation()}Admin/SalesCampaigns/Configure";
}
```

### Issue 2: Plugin Does Not Appear in Plugin List

**Cause**: Plugin is not discovered by nopCommerce.

**Solution**:
1. Verify `plugin.json` exists and is valid JSON
2. Check that `SystemName` matches: `NopStation.Widgets.SalesCampaigns`
3. Ensure `SupportedVersions` includes your nopCommerce version
4. Delete `Plugins/bin` and `Plugins/Uploaded` folders
5. Restart application

### Issue 3: Installation Method Not Called

**Cause**: The `InstallAsync()` method in the plugin is not being invoked.

**Solution**:
1. Ensure the plugin inherits from `BasePlugin`
2. Verify the plugin implements `IWidgetPlugin`
3. Check for compilation errors in the plugin
4. Review the nopCommerce error log at: **System ? Log**

### Issue 4: Database Tables Not Created

**Cause**: Migration not executed during installation.

**Solution**:
1. The plugin uses FluentMigrator for schema creation
2. Tables are created automatically during first plugin installation
3. If tables don't exist, check:
   - **System ? Log** for migration errors
   - SQL Server permissions for the nopCommerce database user
   - Database connection string is correct

**Manual Creation** (if needed):
```sql
-- Run this SQL if automatic migration fails
-- Tables: Campaign, CampaignCondition, CampaignProductOverride, CampaignProductMapping
-- See SCHEMA_DESIGN.md for complete schema
```

### Issue 5: Scheduled Task Not Running

**Cause**: Scheduled task not created or not enabled.

**Solution**:
1. Navigate to: **Configuration ? Schedule Tasks**
2. Find "Sales Campaigns - Apply/Rollback Prices"
3. Verify:
   - Task is **Enabled**
   - **Seconds** is set (default: 300 for 5 minutes)
   - **Stop on Error** is unchecked
4. Click "Run now" to test manually
5. Check **System ? Log** for errors

### Issue 6: Countdown Timer Not Displaying

**Cause**: Multiple possible causes.

**Solution**:
1. Verify `ShowCountdownTimer` setting is enabled in plugin configuration
2. Ensure campaign has an **End Date** (timers only show for campaigns with end dates)
3. Check that campaign is **Enabled** and currently **Active**
4. Verify widget zones are configured in `SalesCampaignsPlugin.cs`:
   ```csharp
   PublicWidgetZones.ProductDetailsTop
   PublicWidgetZones.ProductBoxAddinfoMiddle
   ```
5. Clear browser cache and refresh page
6. Check browser console for JavaScript errors

### Issue 7: Prices Not Applying Automatically

**Cause**: Scheduled task not running or campaign conditions not met.

**Solution**:
1. Verify scheduled task is enabled and running
2. Check campaign settings:
   - Campaign is **Enabled**
   - **Start Date** is in the past
   - **End Date** is in the future (or empty)
   - **Schedule Pattern** matches current day/time
3. Verify products meet campaign conditions
4. Check **System ? Log** for price application errors
5. Run scheduled task manually from **Schedule Tasks** page

### Issue 8: Admin Menu Item Not Appearing

**Cause**: Event consumer not registered or menu caching.

**Solution**:
1. Restart the application
2. Clear browser cache
3. Check that `AdminMenuEventConsumer.cs` exists
4. Verify the menu item is added under **Configuration** menu
5. Check for any exceptions in **System ? Log**

### Issue 9: Build Errors After Deployment

**Cause**: Missing dependencies or version mismatch.

**Solution**:
1. Ensure all referenced assemblies are available
2. Verify nopCommerce version matches `SupportedVersions` in plugin.json
3. Check that .NET 9.0 is installed
4. Rebuild the plugin project
5. Review compilation errors in build output

### Issue 10: Permission Denied Errors

**Cause**: User lacks necessary permissions.

**Solution**:
1. Ensure you're logged in as an administrator
2. Check that administrator role has "Manage Plugins" permission
3. Navigate to: **Configuration ? Access Control List**
4. Grant "Manage Plugins" permission to administrator role
5. Log out and log back in

---

## ?? Diagnostic Checklist

Before reporting an issue, verify the following:

- [ ] nopCommerce version 4.60 - 4.90
- [ ] .NET 9.0 runtime installed
- [ ] Plugin files properly copied to `/Plugins/` folder
- [ ] Application restarted after deployment
- [ ] Plugin appears in **Configuration ? Local Plugins**
- [ ] Plugin installed successfully (no errors in log)
- [ ] Database tables created (check SQL Server)
- [ ] Scheduled task exists and is enabled
- [ ] Plugin configuration page accessible
- [ ] No errors in **System ? Log**
- [ ] Browser cache cleared

---

## ?? Configuration Page URL

After successful installation, the configuration page should be accessible at:

```
https://yourdomain.com/Admin/SalesCampaigns/Configure
```

Or navigate via:
**Admin ? Configuration ? Local Plugins ? Sales Campaigns ? Configure**

---

## ?? Manual Database Table Creation

If automatic migration fails, create tables manually:

```sql
-- Campaign Table
CREATE TABLE [dbo].[Campaign](
    [Id] [int] IDENTITY(1,1) NOT NULL,
    [Name] [nvarchar](255) NOT NULL,
    [Enabled] [bit] NOT NULL,
    [SalesCategoryId] [int] NOT NULL,
    [WidgetZones] [nvarchar](max) NULL,
    [DiscountType] [int] NOT NULL,
    [DiscountValue] [decimal](18, 4) NOT NULL,
    [CentsOverride] [int] NULL,
    [StartDateUtc] [datetime2](7) NULL,
    [EndDateUtc] [datetime2](7) NULL,
    [SchedulePattern] [int] NOT NULL,
    [ScheduleDays] [nvarchar](100) NULL,
    [FromTimeMinutes] [int] NULL,
    [ToTimeMinutes] [int] NULL,
    [DisplayOrder] [int] NOT NULL,
    [ShowCountdownTimer] [bit] NOT NULL,
    [CreatedOnUtc] [datetime2](7) NOT NULL,
    [UpdatedOnUtc] [datetime2](7) NOT NULL,
    CONSTRAINT [PK_Campaign] PRIMARY KEY CLUSTERED ([Id] ASC)
);

-- CampaignCondition Table
CREATE TABLE [dbo].[CampaignCondition](
    [Id] [int] IDENTITY(1,1) NOT NULL,
    [CampaignId] [int] NOT NULL,
    [GroupId] [int] NOT NULL,
    [ConditionType] [int] NOT NULL,
    [ComparisonOperator] [int] NOT NULL,
    [Value] [nvarchar](500) NOT NULL,
    [Active] [bit] NOT NULL,
    CONSTRAINT [PK_CampaignCondition] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_CampaignCondition_Campaign] FOREIGN KEY([CampaignId]) REFERENCES [dbo].[Campaign] ([Id]) ON DELETE CASCADE
);

-- CampaignProductOverride Table
CREATE TABLE [dbo].[CampaignProductOverride](
    [Id] [int] IDENTITY(1,1) NOT NULL,
    [CampaignId] [int] NOT NULL,
    [ProductId] [int] NOT NULL,
    [IsIncluded] [bit] NOT NULL,
    CONSTRAINT [PK_CampaignProductOverride] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_CampaignProductOverride_Campaign] FOREIGN KEY([CampaignId]) REFERENCES [dbo].[Campaign] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_CampaignProductOverride_Product] FOREIGN KEY([ProductId]) REFERENCES [dbo].[Product] ([Id]) ON DELETE CASCADE
);

-- CampaignProductMapping Table
CREATE TABLE [dbo].[CampaignProductMapping](
    [Id] [int] IDENTITY(1,1) NOT NULL,
    [CampaignId] [int] NOT NULL,
    [ProductId] [int] NOT NULL,
    [OriginalPrice] [decimal](18, 4) NOT NULL,
    [CampaignPrice] [decimal](18, 4) NOT NULL,
    [AppliedOnUtc] [datetime2](7) NOT NULL,
    [IsActive] [bit] NOT NULL,
    CONSTRAINT [PK_CampaignProductMapping] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_CampaignProductMapping_Campaign] FOREIGN KEY([CampaignId]) REFERENCES [dbo].[Campaign] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_CampaignProductMapping_Product] FOREIGN KEY([ProductId]) REFERENCES [dbo].[Product] ([Id]) ON DELETE CASCADE
);

-- Create Indexes
CREATE NONCLUSTERED INDEX [IX_Campaign_Enabled] ON [dbo].[Campaign]([Enabled] ASC);
CREATE NONCLUSTERED INDEX [IX_CampaignCondition_CampaignId] ON [dbo].[CampaignCondition]([CampaignId] ASC);
CREATE NONCLUSTERED INDEX [IX_CampaignProductMapping_CampaignId_ProductId] ON [dbo].[CampaignProductMapping]([CampaignId] ASC, [ProductId] ASC);
```

---

## ?? Support Resources

### Documentation
- **Schema Design**: See `SCHEMA_DESIGN.md`
- **Sprint Summaries**: See `SPRINT1_SUMMARY.md` through `SPRINT5_SUMMARY.md`
- **Project Completion**: See `PROJECT_COMPLETION_SUMMARY.md`

### Log Files
Check nopCommerce logs for detailed error information:
- **Admin ? System ? Log**
- Filter by log level: Error, Warning
- Search for "SalesCampaigns" or "Campaign"

### Debugging
Enable detailed logging in plugin configuration:
- Set **Enable Logging** = true
- Run scheduled task manually
- Check log for detailed execution information

---

## ? Post-Installation Verification

After successful installation, verify the following works:

1. ? Configuration page loads
2. ? Campaign list page loads
3. ? Can create a new campaign
4. ? Can edit an existing campaign
5. ? Can delete a campaign
6. ? Scheduled task exists in task list
7. ? Admin menu item appears under Configuration
8. ? No errors in System ? Log

---

## ?? Success!

If all checks pass, your Sales Campaigns plugin is successfully installed and ready to use!

**Next Steps**:
1. Create your first sales campaign
2. Configure campaign conditions
3. Test price application
4. Monitor scheduled task execution
5. Verify countdown timers display on product pages

---

**Installation Guide Version**: 1.0  
**Last Updated**: January 24, 2025  
**Plugin Version**: 1.0.0  
**nopCommerce Version**: 4.60 - 4.90

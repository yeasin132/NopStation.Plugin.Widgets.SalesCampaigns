using System.Collections.Generic;
using System.Threading.Tasks;
using Nop.Core;
using NopStation.Plugin.Widgets.SalesCampaigns.Domain;

namespace NopStation.Plugin.Widgets.SalesCampaigns.Services;

/// <summary>
/// Campaign service interface
/// </summary>
public interface ICampaignService
{
    /// <summary>
    /// Gets a campaign by identifier
    /// </summary>
    /// <param name="campaignId">Campaign identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the campaign
    /// </returns>
    Task<Campaign> GetCampaignByIdAsync(int campaignId);

    /// <summary>
    /// Gets a campaign by name
    /// </summary>
    /// <param name="name">Campaign name</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the campaign or null
    /// </returns>
    Task<Campaign> GetCampaignByNameAsync(string name);

    /// <summary>
    /// Gets all campaigns
    /// </summary>
    /// <param name="enabled">Filter by enabled status; null to load all campaigns</param>
    /// <param name="pageIndex">Page index</param>
    /// <param name="pageSize">Page size</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the paged list of campaigns
    /// </returns>
    Task<IPagedList<Campaign>> GetAllCampaignsAsync(bool? enabled = null, int pageIndex = 0, int pageSize = int.MaxValue);

    /// <summary>
    /// Gets active campaigns
    /// </summary>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the list of active campaigns
    /// </returns>
    Task<IList<Campaign>> GetActiveCampaignsAsync();

    /// <summary>
    /// Inserts a campaign
    /// </summary>
    /// <param name="campaign">Campaign</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    Task InsertCampaignAsync(Campaign campaign);

    /// <summary>
    /// Updates a campaign
    /// </summary>
    /// <param name="campaign">Campaign</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    Task UpdateCampaignAsync(Campaign campaign);

    /// <summary>
    /// Deletes a campaign
    /// </summary>
    /// <param name="campaign">Campaign</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    Task DeleteCampaignAsync(Campaign campaign);

    /// <summary>
    /// Gets campaign conditions by campaign identifier
    /// </summary>
    /// <param name="campaignId">Campaign identifier</param>
    /// <param name="active">Filter by active status; null to load all conditions</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the list of campaign conditions
    /// </returns>
    Task<IList<CampaignCondition>> GetCampaignConditionsByCampaignIdAsync(int campaignId, bool? active = null);

    /// <summary>
    /// Gets a campaign condition by identifier
    /// </summary>
    /// <param name="campaignConditionId">Campaign condition identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the campaign condition
    /// </returns>
    Task<CampaignCondition> GetCampaignConditionByIdAsync(int campaignConditionId);

    /// <summary>
    /// Inserts a campaign condition
    /// </summary>
    /// <param name="campaignCondition">Campaign condition</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    Task InsertCampaignConditionAsync(CampaignCondition campaignCondition);

    /// <summary>
    /// Updates a campaign condition
    /// </summary>
    /// <param name="campaignCondition">Campaign condition</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    Task UpdateCampaignConditionAsync(CampaignCondition campaignCondition);

    /// <summary>
    /// Deletes a campaign condition
    /// </summary>
    /// <param name="campaignCondition">Campaign condition</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    Task DeleteCampaignConditionAsync(CampaignCondition campaignCondition);

    /// <summary>
    /// Gets campaign product overrides by campaign identifier
    /// </summary>
    /// <param name="campaignId">Campaign identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the list of campaign product overrides
    /// </returns>
    Task<IList<CampaignProductOverride>> GetCampaignProductOverridesByCampaignIdAsync(int campaignId);

    /// <summary>
    /// Gets a campaign product override by identifier
    /// </summary>
    /// <param name="campaignProductOverrideId">Campaign product override identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the campaign product override
    /// </returns>
    Task<CampaignProductOverride> GetCampaignProductOverrideByIdAsync(int campaignProductOverrideId);

    /// <summary>
    /// Inserts a campaign product override
    /// </summary>
    /// <param name="campaignProductOverride">Campaign product override</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    Task InsertCampaignProductOverrideAsync(CampaignProductOverride campaignProductOverride);

    /// <summary>
    /// Updates a campaign product override
    /// </summary>
    /// <param name="campaignProductOverride">Campaign product override</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    Task UpdateCampaignProductOverrideAsync(CampaignProductOverride campaignProductOverride);

    /// <summary>
    /// Deletes a campaign product override
    /// </summary>
    /// <param name="campaignProductOverride">Campaign product override</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    Task DeleteCampaignProductOverrideAsync(CampaignProductOverride campaignProductOverride);

    /// <summary>
    /// Checks if a product is explicitly overridden for a campaign
    /// </summary>
    /// <param name="campaignId">Campaign identifier</param>
    /// <param name="productId">Product identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the campaign product override or null
    /// </returns>
    Task<CampaignProductOverride> GetCampaignProductOverrideAsync(int campaignId, int productId);
}

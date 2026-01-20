using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Nop.Core;
using Nop.Data;
using NopStation.Plugin.Widgets.SalesCampaigns.Domain;

namespace NopStation.Plugin.Widgets.SalesCampaigns.Services;

/// <summary>
/// Campaign service implementation
/// </summary>
public class CampaignService : ICampaignService
{
    private readonly IRepository<Campaign> _campaignRepository;
    private readonly IRepository<CampaignCondition> _campaignConditionRepository;
    private readonly IRepository<CampaignProductOverride> _campaignProductOverrideRepository;

    public CampaignService(
        IRepository<Campaign> campaignRepository,
        IRepository<CampaignCondition> campaignConditionRepository,
        IRepository<CampaignProductOverride> campaignProductOverrideRepository)
    {
        _campaignRepository = campaignRepository;
        _campaignConditionRepository = campaignConditionRepository;
        _campaignProductOverrideRepository = campaignProductOverrideRepository;
    }

    public virtual async Task<Campaign> GetCampaignByIdAsync(int campaignId)
    {
        return await _campaignRepository.GetByIdAsync(campaignId, cache => default);
    }

    public virtual async Task<Campaign> GetCampaignByNameAsync(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return null;

        var normalizedName = name.Trim().ToLowerInvariant();

        return await _campaignRepository.Table
            .FirstOrDefaultAsync(c => c.Name != null && c.Name.ToLower() == normalizedName);
    }

    public virtual async Task<IPagedList<Campaign>> GetAllCampaignsAsync(bool? enabled = null, int pageIndex = 0, int pageSize = int.MaxValue)
    {
        var campaigns = _campaignRepository.Table;

        if (enabled.HasValue)
            campaigns = campaigns.Where(c => c.Enabled == enabled.Value);

        campaigns = campaigns.OrderBy(c => c.DisplayOrder).ThenBy(c => c.Name);

        return await campaigns.ToPagedListAsync(pageIndex, pageSize);
    }

    public virtual async Task<IList<Campaign>> GetActiveCampaignsAsync()
    {
        var now = DateTime.UtcNow;

        var query = _campaignRepository.Table
            .Where(c => c.Enabled)
            .Where(c => !c.StartDateUtc.HasValue || c.StartDateUtc.Value <= now)
            .Where(c => !c.EndDateUtc.HasValue || c.EndDateUtc.Value >= now)
            .OrderBy(c => c.DisplayOrder)
            .ThenBy(c => c.Name);

        return await query.ToListAsync();
    }

    public virtual async Task InsertCampaignAsync(Campaign campaign)
    {
        ArgumentNullException.ThrowIfNull(campaign);

        campaign.CreatedOnUtc = DateTime.UtcNow;
        campaign.UpdatedOnUtc = DateTime.UtcNow;

        await _campaignRepository.InsertAsync(campaign);
    }

    public virtual async Task UpdateCampaignAsync(Campaign campaign)
    {
        ArgumentNullException.ThrowIfNull(campaign);

        campaign.UpdatedOnUtc = DateTime.UtcNow;

        await _campaignRepository.UpdateAsync(campaign);
    }

    public virtual async Task DeleteCampaignAsync(Campaign campaign)
    {
        ArgumentNullException.ThrowIfNull(campaign);

        await _campaignRepository.DeleteAsync(campaign);
    }

    public virtual async Task<IList<CampaignCondition>> GetCampaignConditionsByCampaignIdAsync(int campaignId, bool? active = null)
    {
        var query = _campaignConditionRepository.Table
            .Where(cc => cc.CampaignId == campaignId);

        if (active.HasValue)
            query = query.Where(cc => cc.Active == active.Value);

        query = query.OrderBy(cc => cc.GroupId).ThenBy(cc => cc.Id);

        return await query.ToListAsync();
    }

    public virtual async Task<CampaignCondition> GetCampaignConditionByIdAsync(int campaignConditionId)
    {
        return await _campaignConditionRepository.GetByIdAsync(campaignConditionId, cache => default);
    }

    public virtual async Task InsertCampaignConditionAsync(CampaignCondition campaignCondition)
    {
        ArgumentNullException.ThrowIfNull(campaignCondition);

        campaignCondition.CreatedOnUtc = DateTime.UtcNow;

        await _campaignConditionRepository.InsertAsync(campaignCondition);
    }

    public virtual async Task UpdateCampaignConditionAsync(CampaignCondition campaignCondition)
    {
        ArgumentNullException.ThrowIfNull(campaignCondition);

        await _campaignConditionRepository.UpdateAsync(campaignCondition);
    }

    public virtual async Task DeleteCampaignConditionAsync(CampaignCondition campaignCondition)
    {
        ArgumentNullException.ThrowIfNull(campaignCondition);

        await _campaignConditionRepository.DeleteAsync(campaignCondition);
    }

    public virtual async Task<IList<CampaignProductOverride>> GetCampaignProductOverridesByCampaignIdAsync(int campaignId)
    {
        var query = _campaignProductOverrideRepository.Table
            .Where(cpo => cpo.CampaignId == campaignId)
            .OrderBy(cpo => cpo.ProductId);

        return await query.ToListAsync();
    }

    public virtual async Task<CampaignProductOverride> GetCampaignProductOverrideByIdAsync(int campaignProductOverrideId)
    {
        return await _campaignProductOverrideRepository.GetByIdAsync(campaignProductOverrideId, cache => default);
    }

    public virtual async Task InsertCampaignProductOverrideAsync(CampaignProductOverride campaignProductOverride)
    {
        ArgumentNullException.ThrowIfNull(campaignProductOverride);

        campaignProductOverride.CreatedOnUtc = DateTime.UtcNow;

        await _campaignProductOverrideRepository.InsertAsync(campaignProductOverride);
    }

    public virtual async Task UpdateCampaignProductOverrideAsync(CampaignProductOverride campaignProductOverride)
    {
        ArgumentNullException.ThrowIfNull(campaignProductOverride);

        await _campaignProductOverrideRepository.UpdateAsync(campaignProductOverride);
    }

    public virtual async Task DeleteCampaignProductOverrideAsync(CampaignProductOverride campaignProductOverride)
    {
        ArgumentNullException.ThrowIfNull(campaignProductOverride);

        await _campaignProductOverrideRepository.DeleteAsync(campaignProductOverride);
    }

    public virtual async Task<CampaignProductOverride> GetCampaignProductOverrideAsync(int campaignId, int productId)
    {
        return await _campaignProductOverrideRepository.Table
            .FirstOrDefaultAsync(cpo => cpo.CampaignId == campaignId && cpo.ProductId == productId);
    }
}

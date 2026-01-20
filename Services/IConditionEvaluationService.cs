using System.Collections.Generic;
using System.Threading.Tasks;
using Nop.Core.Domain.Catalog;
using NopStation.Plugin.Widgets.SalesCampaigns.Domain;

namespace NopStation.Plugin.Widgets.SalesCampaigns.Services;

/// <summary>
/// Condition evaluation service interface
/// </summary>
public interface IConditionEvaluationService
{
    /// <summary>
    /// Gets eligible products for a campaign based on conditions and overrides
    /// </summary>
    /// <param name="campaign">Campaign</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the list of eligible product IDs
    /// </returns>
    Task<IList<int>> GetEligibleProductIdsAsync(Campaign campaign);

    /// <summary>
    /// Checks if a product is eligible for a campaign
    /// </summary>
    /// <param name="product">Product</param>
    /// <param name="campaign">Campaign</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains true if eligible; otherwise false
    /// </returns>
    Task<bool> IsProductEligibleAsync(Product product, Campaign campaign);

    /// <summary>
    /// Evaluates campaign conditions for a product
    /// </summary>
    /// <param name="product">Product</param>
    /// <param name="conditions">List of campaign conditions grouped by GroupId</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains true if product matches conditions; otherwise false
    /// </returns>
    Task<bool> EvaluateConditionsAsync(Product product, IList<CampaignCondition> conditions);
}

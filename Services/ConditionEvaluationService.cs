using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Nop.Core.Domain.Catalog;
using Nop.Data;
using Nop.Services.Catalog;
using NopStation.Plugin.Widgets.SalesCampaigns.Domain;

namespace NopStation.Plugin.Widgets.SalesCampaigns.Services;

/// <summary>
/// Condition evaluation service implementation
/// </summary>
public class ConditionEvaluationService : IConditionEvaluationService
{
    private readonly ICampaignService _campaignService;
    private readonly IProductService _productService;
    private readonly IRepository<Product> _productRepository;
    private readonly IRepository<ProductCategory> _productCategoryRepository;
    private readonly IRepository<ProductManufacturer> _productManufacturerRepository;
    private readonly IRepository<ProductAttributeMapping> _productAttributeMappingRepository;
    private readonly IRepository<ProductAttributeValue> _productAttributeValueRepository;
    private readonly IRepository<CampaignProductMapping> _campaignProductMappingRepository;

    public ConditionEvaluationService(
        ICampaignService campaignService,
        IProductService productService,
        IRepository<Product> productRepository,
        IRepository<ProductCategory> productCategoryRepository,
        IRepository<ProductManufacturer> productManufacturerRepository,
        IRepository<ProductAttributeMapping> productAttributeMappingRepository,
        IRepository<ProductAttributeValue> productAttributeValueRepository,
        IRepository<CampaignProductMapping> campaignProductMappingRepository)
    {
        _campaignService = campaignService;
        _productService = productService;
        _productRepository = productRepository;
        _productCategoryRepository = productCategoryRepository;
        _productManufacturerRepository = productManufacturerRepository;
        _productAttributeMappingRepository = productAttributeMappingRepository;
        _productAttributeValueRepository = productAttributeValueRepository;
        _campaignProductMappingRepository = campaignProductMappingRepository;
    }

    public virtual async Task<IList<int>> GetEligibleProductIdsAsync(Campaign campaign)
    {
        ArgumentNullException.ThrowIfNull(campaign);

        var eligibleProductIds = new HashSet<int>();

        var conditions = await _campaignService.GetCampaignConditionsByCampaignIdAsync(campaign.Id, active: true);
        var overrides = await _campaignService.GetCampaignProductOverridesByCampaignIdAsync(campaign.Id);

        var excludedProductIds = overrides.Where(o => !o.IsIncluded).Select(o => o.ProductId).Distinct().ToList();
        var includedProductIds = overrides.Where(o => o.IsIncluded).Select(o => o.ProductId).Distinct().ToList();

        HashSet<int> salesCategoryProductIds = null;
        if (campaign.SalesCategoryId > 0)
        {
            salesCategoryProductIds = (await _productCategoryRepository.Table
                .Where(pc => pc.CategoryId == campaign.SalesCategoryId)
                .Select(pc => pc.ProductId)
                .ToListAsync())
                .ToHashSet();
        }

        if (conditions.Any())
        {
            var conditionMatchedProductIds = await GetProductIdsByConditionsAsync(conditions);
            eligibleProductIds.UnionWith(conditionMatchedProductIds);
        }
        else if (salesCategoryProductIds is { Count: > 0 })
        {
            eligibleProductIds.UnionWith(salesCategoryProductIds);
        }

        if (includedProductIds.Any())
            eligibleProductIds.UnionWith(includedProductIds);

        if (salesCategoryProductIds is { Count: > 0 })
            eligibleProductIds.IntersectWith(salesCategoryProductIds);

        eligibleProductIds.ExceptWith(excludedProductIds);

        var validProductIds = await FilterValidProductsAsync(eligibleProductIds.ToList(), campaign.Id);

        return validProductIds;
    }

    public virtual async Task<bool> IsProductEligibleAsync(Product product, Campaign campaign)
    {
        ArgumentNullException.ThrowIfNull(product);
        ArgumentNullException.ThrowIfNull(campaign);

        if (!IsValidProduct(product))
            return false;

        if (campaign.SalesCategoryId > 0)
        {
            var inSalesCategory = await _productCategoryRepository.Table
                .AnyAsync(pc => pc.ProductId == product.Id && pc.CategoryId == campaign.SalesCategoryId);
            if (!inSalesCategory)
                return false;
        }

        var productOverride = await _campaignService.GetCampaignProductOverrideAsync(campaign.Id, product.Id);
        if (productOverride != null)
            return productOverride.IsIncluded;

        var conditions = await _campaignService.GetCampaignConditionsByCampaignIdAsync(campaign.Id, active: true);
        if (conditions.Any())
            return await EvaluateConditionsAsync(product, conditions);

        return campaign.SalesCategoryId > 0;
    }

    public virtual async Task<bool> EvaluateConditionsAsync(Product product, IList<CampaignCondition> conditions)
    {
        ArgumentNullException.ThrowIfNull(product);

        if (!conditions.Any())
            return false;

        var groupedConditions = conditions.GroupBy(c => c.GroupId);

        foreach (var group in groupedConditions)
        {
            var groupConditions = group.ToList();
            var allConditionsMatch = true;

            foreach (var condition in groupConditions)
            {
                var matches = await EvaluateSingleConditionAsync(product, condition);
                if (!matches)
                {
                    allConditionsMatch = false;
                    break;
                }
            }

            if (allConditionsMatch)
                return true;
        }

        return false;
    }

    private async Task<IList<int>> GetProductIdsByConditionsAsync(IList<CampaignCondition> conditions)
    {
        var groupedConditions = conditions.GroupBy(c => c.GroupId);
        var allProductIds = new HashSet<int>();

        foreach (var group in groupedConditions)
        {
            var groupProductIds = await GetProductIdsByConditionGroupAsync(group.ToList());
            allProductIds.UnionWith(groupProductIds);
        }

        return allProductIds.ToList();
    }

    private async Task<IList<int>> GetProductIdsByConditionGroupAsync(IList<CampaignCondition> conditions)
    {
        if (!conditions.Any())
            return new List<int>();

        var stockConditions = conditions
            .Where(condition => condition.ConditionType == ConditionType.StockQuantity)
            .ToList();

        var nonStockConditions = conditions
            .Where(condition => condition.ConditionType != ConditionType.StockQuantity)
            .ToList();

        IQueryable<Product> query = _productRepository.Table;

        foreach (var condition in nonStockConditions)
        {
            query = await ApplyConditionToQueryAsync(query, condition);
        }

        if (!stockConditions.Any())
            return await query.Select(p => p.Id).ToListAsync();

            var products = await query.ToListAsync();
            var productIds = new List<int>();

            foreach (var product in products)
            {
                var totalStock = await GetEffectiveStockQuantityAsync(product);
                var matches = true;

            foreach (var condition in stockConditions)
            {
                if (!condition.StockQuantityValue.HasValue ||
                    !EvaluateStockCondition(totalStock, condition.ComparisonOperator, condition.StockQuantityValue.Value))
                {
                    matches = false;
                    break;
                }
            }

            if (matches)
                productIds.Add(product.Id);
        }

        return productIds;
    }

    private async Task<IQueryable<Product>> ApplyConditionToQueryAsync(IQueryable<Product> query, CampaignCondition condition)
    {
        switch (condition.ConditionType)
        {
            case ConditionType.Category:
                if (condition.CategoryId.HasValue)
                {
                    var productIds = await _productCategoryRepository.Table
                        .Where(pc => pc.CategoryId == condition.CategoryId.Value)
                        .Select(pc => pc.ProductId)
                        .ToListAsync();
                    query = query.Where(p => productIds.Contains(p.Id));
                }
                break;

            case ConditionType.Manufacturer:
                if (condition.ManufacturerId.HasValue)
                {
                    var productIds = await _productManufacturerRepository.Table
                        .Where(pm => pm.ManufacturerId == condition.ManufacturerId.Value)
                        .Select(pm => pm.ProductId)
                        .ToListAsync();
                    query = query.Where(p => productIds.Contains(p.Id));
                }
                break;

            case ConditionType.StockQuantity:
                if (condition.StockQuantityValue.HasValue)
                {
                    query = condition.ComparisonOperator switch
                    {
                        ComparisonOperator.Equal => query.Where(p => p.StockQuantity == condition.StockQuantityValue.Value),
                        ComparisonOperator.GreaterThan => query.Where(p => p.StockQuantity > condition.StockQuantityValue.Value),
                        ComparisonOperator.LessThan => query.Where(p => p.StockQuantity < condition.StockQuantityValue.Value),
                        ComparisonOperator.GreaterThanOrEqual => query.Where(p => p.StockQuantity >= condition.StockQuantityValue.Value),
                        ComparisonOperator.LessThanOrEqual => query.Where(p => p.StockQuantity <= condition.StockQuantityValue.Value),
                        _ => query
                    };
                }
                break;

            case ConditionType.ProductType:
                if (condition.ProductTypeId.HasValue)
                {
                    query = query.Where(p => p.ProductTypeId == condition.ProductTypeId.Value);
                }
                break;

            case ConditionType.ProductAttribute:
                if (condition.ProductAttributeId.HasValue)
                {
                    var mappingQuery = _productAttributeMappingRepository.Table
                        .Where(pam => pam.ProductAttributeId == condition.ProductAttributeId.Value);

                    IQueryable<int> productIdsQuery;
                    if (!string.IsNullOrWhiteSpace(condition.ProductAttributeValue))
                    {
                        productIdsQuery = from pam in mappingQuery
                            join pav in _productAttributeValueRepository.Table
                                on pam.Id equals pav.ProductAttributeMappingId
                            where pav.Name == condition.ProductAttributeValue
                            select pam.ProductId;
                    }
                    else
                    {
                        productIdsQuery = mappingQuery.Select(pam => pam.ProductId);
                    }

                    var productIds = await productIdsQuery.Distinct().ToListAsync();
                    query = query.Where(p => productIds.Contains(p.Id));
                }
                break;
        }

        return query;
    }

    private async Task<bool> EvaluateSingleConditionAsync(Product product, CampaignCondition condition)
    {
        switch (condition.ConditionType)
        {
            case ConditionType.Category:
                if (condition.CategoryId.HasValue)
                {
                    var hasCategory = await _productCategoryRepository.Table
                        .AnyAsync(pc => pc.ProductId == product.Id && pc.CategoryId == condition.CategoryId.Value);
                    return hasCategory;
                }
                break;

            case ConditionType.Manufacturer:
                if (condition.ManufacturerId.HasValue)
                {
                    var hasManufacturer = await _productManufacturerRepository.Table
                        .AnyAsync(pm => pm.ProductId == product.Id && pm.ManufacturerId == condition.ManufacturerId.Value);
                    return hasManufacturer;
                }
                break;

            case ConditionType.StockQuantity:
                if (condition.StockQuantityValue.HasValue)
                {
                    var totalStock = await GetEffectiveStockQuantityAsync(product);
                    return EvaluateStockCondition(totalStock, condition.ComparisonOperator, condition.StockQuantityValue.Value);
                }
                break;

            case ConditionType.ProductType:
                if (condition.ProductTypeId.HasValue)
                {
                    return product.ProductTypeId == condition.ProductTypeId.Value;
                }
                break;

            case ConditionType.ProductAttribute:
                if (condition.ProductAttributeId.HasValue)
                {
                    var mappingQuery = _productAttributeMappingRepository.Table
                        .Where(pam => pam.ProductId == product.Id)
                        .Where(pam => pam.ProductAttributeId == condition.ProductAttributeId.Value);

                    if (!string.IsNullOrWhiteSpace(condition.ProductAttributeValue))
                    {
                        var hasValue = await (from pam in mappingQuery
                            join pav in _productAttributeValueRepository.Table
                                on pam.Id equals pav.ProductAttributeMappingId
                            where pav.Name == condition.ProductAttributeValue
                            select pav.Id).AnyAsync();
                        return hasValue;
                    }

                    return await mappingQuery.AnyAsync();
                }
                break;
        }

        return false;
    }

    private static bool EvaluateStockCondition(int stockQuantity, ComparisonOperator comparisonOperator, int threshold)
    {
        return comparisonOperator switch
        {
            ComparisonOperator.Equal => stockQuantity == threshold,
            ComparisonOperator.GreaterThan => stockQuantity > threshold,
            ComparisonOperator.LessThan => stockQuantity < threshold,
            ComparisonOperator.GreaterThanOrEqual => stockQuantity >= threshold,
            ComparisonOperator.LessThanOrEqual => stockQuantity <= threshold,
            _ => false
        };
    }

    private async Task<int> GetEffectiveStockQuantityAsync(Product product)
    {
        if (product.ManageInventoryMethodId == (int)ManageInventoryMethod.DontManageStock)
            return product.StockQuantity;

        return await _productService.GetTotalStockQuantityAsync(product);
    }

    private async Task<IList<int>> FilterValidProductsAsync(IList<int> productIds, int campaignId)
    {
        if (!productIds.Any())
            return new List<int>();

        var activeMappingProductIds = await _campaignProductMappingRepository.Table
            .Where(mapping => mapping.CampaignId == campaignId && mapping.IsActive && productIds.Contains(mapping.ProductId))
            .Select(mapping => mapping.ProductId)
            .ToListAsync();

        var validProductIds = await _productRepository.Table
            .Where(p => productIds.Contains(p.Id))
            .Where(p => p.Published && !p.Deleted)
            .Where(p => p.OldPrice == 0 || activeMappingProductIds.Contains(p.Id))
            .Where(p => p.ProductTypeId == (int)ProductType.SimpleProduct)
            .Select(p => p.Id)
            .ToListAsync();

        return validProductIds;
    }

    private bool IsValidProduct(Product product)
    {
        return product.Published &&
               !product.Deleted &&
               product.OldPrice == 0 &&
               product.ProductTypeId == (int)ProductType.SimpleProduct;
    }
}

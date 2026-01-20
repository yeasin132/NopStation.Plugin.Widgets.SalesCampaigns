# Sales Campaigns Plugin - Quick Reference

## ? Completed Tasks

### 1. Database Schema Design
- **Campaign** entity with 18 properties covering all requirements from sections 6.1, 6.2
- **CampaignCondition** entity supporting 5 condition types with Logical AND via GroupId
- **CampaignProductOverride** entity for explicit include/exclude functionality
- 4 supporting enums: DiscountType, SchedulePattern, ConditionType, ComparisonOperator

### 2. Entity Builders (Fluent Mapping)
- `CampaignBuilder.cs` - Defines string length constraints for Campaign
- `CampaignConditionBuilder.cs` - Foreign key relationships with nullable columns
- `CampaignProductOverrideBuilder.cs` - Simple two-FK mapping

### 3. Migration File
- `SalesCampaignsSchemaMigration.cs` - FluentMigrator installation migration
- Uses `AutoReversingMigration` for automatic Down() generation
- Follows nopCommerce 4.90 standards with `Create.TableFor<T>()`

---

## ?? Key Schema Features

### Logical AND Behavior (Requirement 6.3)
```
Example Condition Group:
- GroupId = 1, ConditionType = Category, CategoryId = 5 (Jewelry)
- GroupId = 1, ConditionType = StockQuantity, Operator = LessThan, Value = 3

Result: Products in "Jewelry" category AND stock quantity less than 3
```

### Multiple Condition Groups (OR Logic)
```
GroupId = 1: (Category = Jewelry AND Stock < 3)
GroupId = 2: (Manufacturer = BrandX)

Final Result: (Group 1 results) OR (Group 2 results)
```

### Product Override Priority
1. Explicitly excluded products ? Always removed
2. Explicitly included products ? Always included (bypass conditions)
3. Condition-matched products ? Added if not excluded

---

## ?? Database Tables

### Campaign
- Core configuration: Name, Enabled, SalesCategoryId
- Discount: DiscountTypeId, DiscountValue, CentsOverride
- Scheduling: StartDateUtc, EndDateUtc, SchedulePatternId, ScheduleDays, FromTimeMinutes, ToTimeMinutes
- Display: WidgetZones, ShowCountdownTimer, DisplayOrder

### CampaignCondition
- References: CampaignId (FK), GroupId (for AND logic)
- Condition Type + Type-Specific Fields:
  - Category: CategoryId (FK)
  - Manufacturer: ManufacturerId (FK)
  - ProductAttribute: ProductAttributeId (FK) + ProductAttributeValue
  - StockQuantity: StockComparisonOperator + StockQuantityValue
  - ProductType: ProductTypeId

### CampaignProductOverride
- CampaignId (FK) + ProductId (FK)
- IsIncluded (true = include, false = exclude)

---

## ?? Supporting Enums

| Enum | Values |
|------|--------|
| **DiscountType** | Percentage = 0, FixedAmount = 1 |
| **SchedulePattern** | None = 0, Daily = 1, Weekly = 2, SpecificDays = 3 |
| **ConditionType** | Category = 1, Manufacturer = 2, ProductAttribute = 3, StockQuantity = 4, ProductType = 5 |
| **ComparisonOperator** | Equal = 0, GreaterThan = 1, LessThan = 2, GreaterThanOrEqual = 3, LessThanOrEqual = 4 |

---

## ?? File Structure
```
Plugins/NopStation.Plugin.Widgets.SalesCampaigns/
??? Domain/
?   ??? Campaign.cs
?   ??? CampaignCondition.cs
?   ??? CampaignProductOverride.cs
?   ??? DiscountType.cs
?   ??? SchedulePattern.cs
?   ??? ConditionType.cs
?   ??? ComparisonOperator.cs
??? Data/
?   ??? SalesCampaignsSchemaMigration.cs
?   ??? Mapping/
?       ??? CampaignBuilder.cs
?       ??? CampaignConditionBuilder.cs
?       ??? CampaignProductOverrideBuilder.cs
??? SCHEMA_DESIGN.md (detailed documentation)
??? QUICK_REFERENCE.md (this file)
```

---

## ?? Next Steps

1. **Plugin Infrastructure**
   - Create `plugin.json`
   - Implement `SalesCampaignsPlugin.cs`
   - Configure `NopStartup.cs` for DI registration

2. **Service Layer**
   - `ICampaignService` - CRUD operations
   - `IConditionEvaluationService` - Evaluate product eligibility
   - `IPriceCalculationService` - Calculate discounted prices
   - `ICampaignScheduleService` - Check if campaign is active

3. **Repository Pattern**
   - `IRepository<Campaign>`
   - `IRepository<CampaignCondition>`
   - `IRepository<CampaignProductOverride>`

4. **Admin Area**
   - Controllers: CampaignController, CampaignConditionController
   - Models: CampaignModel, CampaignConditionModel, CampaignProductOverrideModel
   - Views: List, Create, Edit, Configure

5. **Scheduled Tasks**
   - Price application task (check active campaigns, apply discounts)
   - Price rollback task (revert prices when campaigns end)

6. **Widgets & Components**
   - Countdown timer view component
   - Product ribbon integration
   - Mega menu integration

---

## ?? Design Compliance

? **nopCommerce 4.90 Standards**
- BaseEntity inheritance
- FluentMigrator for schema changes
- NopEntityBuilder pattern
- Foreign key extensions
- UTC datetime fields
- Partial classes for extensibility

? **Requirements Coverage (Sections 6.1-6.3)**
- 6.1: Campaign CRUD operations ?
- 6.2: Discount config, widget zones, cents override ?
- 6.3: Condition-based filtering with logical AND ?

? **Best Practices**
- Nullable foreign keys for conditional fields
- Enum-backed integer fields
- Comma-separated strings for flexible lists
- Minutes from midnight for time storage
- Created/Updated audit fields

---

**Version**: 1.0  
**Last Updated**: 2024-01-15  
**Status**: Schema Complete ?

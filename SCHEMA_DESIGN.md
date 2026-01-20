# Sales Campaigns Plugin - Database Schema Design

## Overview
This document describes the database schema design for the NopStation Sales Campaigns plugin, aligned with requirements sections 6.1, 6.2, and 6.3.

---

## Entity Design

### 1. **Campaign** (Main Entity)

**Purpose**: Represents a sales campaign with configuration for discounts, scheduling, and display settings.

**Key Features**:
- Campaign identity and basic settings (6.1)
- Discount configuration (percentage/fixed amount) (6.2)
- Psychological pricing with cents override (6.2)
- Scheduling patterns (daily, weekly, specific days) (6.5)
- Time-of-day control (FromTimeMinutes, ToTimeMinutes) (6.5)
- Widget zone configuration for countdown timers (6.2)

**Schema**:
```
Campaign
??? Id (int, PK, Identity)
??? Name (nvarchar(200), NOT NULL)
??? Enabled (bit, NOT NULL)
??? SalesCategoryId (int, NOT NULL)
??? WidgetZones (nvarchar(500), NULL)
??? DiscountTypeId (int, NOT NULL)
??? DiscountValue (decimal(18,4), NOT NULL)
??? CentsOverride (int, NULL)
??? StartDateUtc (datetime2, NULL)
??? EndDateUtc (datetime2, NULL)
??? SchedulePatternId (int, NOT NULL)
??? ScheduleDays (nvarchar(50), NULL)
??? FromTimeMinutes (int, NULL)
??? ToTimeMinutes (int, NULL)
??? DisplayOrder (int, NOT NULL)
??? ShowCountdownTimer (bit, NOT NULL)
??? CreatedOnUtc (datetime2, NOT NULL)
??? UpdatedOnUtc (datetime2, NOT NULL)
```

**Enums**:
- `DiscountType`: Percentage = 0, FixedAmount = 1
- `SchedulePattern`: None = 0, Daily = 1, Weekly = 2, SpecificDays = 3

---

### 2. **CampaignCondition** (Dynamic Product Selection)

**Purpose**: Enables condition-based product filtering with **Logical AND behavior** within condition groups.

**Key Features** (6.3):
- Multiple condition types: Category, Manufacturer, ProductAttribute, StockQuantity, ProductType
- GroupId for logical grouping
- Logical AND evaluation: All conditions with same GroupId must be satisfied
- Support for multiple condition groups per campaign

**Schema**:
```
CampaignCondition
??? Id (int, PK, Identity)
??? CampaignId (int, NOT NULL, FK ? Campaign)
??? GroupId (int, NOT NULL)
??? ConditionTypeId (int, NOT NULL)
??? CategoryId (int, NULL, FK ? Category)
??? ManufacturerId (int, NULL, FK ? Manufacturer)
??? ProductAttributeId (int, NULL, FK ? ProductAttribute)
??? ProductAttributeValue (nvarchar(400), NULL)
??? StockComparisonOperator (int, NULL)
??? StockQuantityValue (int, NULL)
??? ProductTypeId (int, NULL)
??? Active (bit, NOT NULL)
??? CreatedOnUtc (datetime2, NOT NULL)
```

**Enums**:
- `ConditionType`: Category = 1, Manufacturer = 2, ProductAttribute = 3, StockQuantity = 4, ProductType = 5
- `ComparisonOperator`: Equal = 0, GreaterThan = 1, LessThan = 2, GreaterThanOrEqual = 3, LessThanOrEqual = 4

**Logical AND Behavior Example**:
```
CampaignId = 1, GroupId = 1
  ??? ConditionType: Category, CategoryId: 5 (Jewelry)
  ??? ConditionType: StockQuantity, Operator: LessThan, Value: 3

Result: Products in "Jewelry" category AND stock quantity less than 3
```

**Multiple Groups (OR between groups)**:
```
GroupId = 1: (Category = Jewelry AND Stock < 3)
GroupId = 2: (Manufacturer = BrandX AND ProductType = Simple)

Result: (Group 1) OR (Group 2)
```

---

### 3. **CampaignProductOverride** (Explicit Include/Exclude)

**Purpose**: Allows explicit product inclusion or exclusion, overriding condition-based selections (6.4).

**Key Features**:
- Toggle override state between Include and Exclude
- Search products by category
- Override condition-based logic

**Schema**:
```
CampaignProductOverride
??? Id (int, PK, Identity)
??? CampaignId (int, NOT NULL, FK ? Campaign)
??? ProductId (int, NOT NULL, FK ? Product)
??? IsIncluded (bit, NOT NULL)
??? CreatedOnUtc (datetime2, NOT NULL)
```

**Logic**:
- `IsIncluded = true`: Product is explicitly included in the campaign
- `IsIncluded = false`: Product is explicitly excluded from the campaign
- Overrides take precedence over condition-based selection

---

## Entity Relationships

```
Campaign (1) ????????< (Many) CampaignCondition
Campaign (1) ????????< (Many) CampaignProductOverride

CampaignCondition (Many) >???? (1) Category [Optional]
CampaignCondition (Many) >???? (1) Manufacturer [Optional]
CampaignCondition (Many) >???? (1) ProductAttribute [Optional]

CampaignProductOverride (Many) >???? (1) Product
```

---

## Condition Evaluation Logic

### Product Selection Algorithm:
1. **Step 1**: Evaluate all condition groups
   - Within each group: Apply logical AND
   - Between groups: Apply logical OR
2. **Step 2**: Apply product overrides
   - Explicitly excluded products are removed
   - Explicitly included products are added (even if conditions don't match)
3. **Step 3**: Filter out products with existing old prices (6.6)
4. **Step 4**: Filter to only simple product types (out of scope for others)

### Example Query Logic (Pseudo-SQL):
```sql
-- Step 1: Get products from conditions
WITH ConditionProducts AS (
    SELECT DISTINCT ProductId
    FROM Products p
    WHERE (
        -- Group 1: All conditions in group must match (AND)
        (p.CategoryId = 5 AND p.StockQuantity < 3)
        OR
        -- Group 2: All conditions in group must match (AND)
        (p.ManufacturerId = 10 AND p.ProductTypeId = 5)
    )
)
-- Step 2: Apply overrides
SELECT p.* 
FROM Products p
WHERE 
    -- Include condition-matched products not explicitly excluded
    (p.Id IN (SELECT ProductId FROM ConditionProducts)
     AND p.Id NOT IN (SELECT ProductId FROM CampaignProductOverride WHERE IsIncluded = 0))
    OR
    -- Include explicitly included products
    (p.Id IN (SELECT ProductId FROM CampaignProductOverride WHERE IsIncluded = 1))
    -- Step 3 & 4: Additional filters
    AND p.OldPrice IS NULL
    AND p.ProductTypeId = 5 -- Simple products only
```

---

## Migration File Structure

**File**: `SalesCampaignsSchemaMigration.cs`

**Key Features**:
- Uses `AutoReversingMigration` for automatic Down() method generation
- Follows nopCommerce 4.90 migration standards
- Uses `Create.TableFor<T>()` extension method
- Entity builders automatically handle column definitions and foreign keys

**Migration Timestamp**: `2024-01-15 00:00:00`
**Process Type**: `MigrationProcessType.Installation`

---

## Entity Builders (Fluent Mapping)

### CampaignBuilder
- Defines explicit string length constraints
- Auto-maps other properties via reflection

### CampaignConditionBuilder
- Defines foreign key relationships
- Nullable foreign keys for conditional fields

### CampaignProductOverrideBuilder
- Simple mapping with two foreign keys
- Composite uniqueness enforced at service layer

---

## Indexing Recommendations (Future Enhancement)

```sql
-- Performance indexes for large datasets
CREATE INDEX IX_CampaignCondition_CampaignId_GroupId ON CampaignCondition(CampaignId, GroupId);
CREATE INDEX IX_CampaignCondition_CategoryId ON CampaignCondition(CategoryId) WHERE CategoryId IS NOT NULL;
CREATE INDEX IX_CampaignCondition_ManufacturerId ON CampaignCondition(ManufacturerId) WHERE ManufacturerId IS NOT NULL;
CREATE INDEX IX_CampaignProductOverride_CampaignId ON CampaignProductOverride(CampaignId);
CREATE UNIQUE INDEX IX_CampaignProductOverride_CampaignId_ProductId ON CampaignProductOverride(CampaignId, ProductId);
CREATE INDEX IX_Campaign_Enabled_StartDateUtc_EndDateUtc ON Campaign(Enabled, StartDateUtc, EndDateUtc);
```

---

## Design Decisions

### 1. **Logical AND within Groups**
- Requirement 6.3 explicitly states "Logical AND behavior within condition groups"
- Implemented via `GroupId` field
- Multiple groups allow OR logic between condition sets

### 2. **Nullable Foreign Keys**
- Conditions use nullable FKs (CategoryId, ManufacturerId, etc.)
- Only relevant FK is populated based on ConditionType
- Reduces need for multiple condition tables

### 3. **Time as Minutes from Midnight**
- `FromTimeMinutes` and `ToTimeMinutes` stored as integers (0-1439)
- Simplifies time-of-day comparisons
- Example: 14:30 = 870 minutes (14*60 + 30)

### 4. **Schedule Days as Comma-Separated String**
- Lightweight storage for specific days
- Example: "0,6" = Sunday and Saturday
- Parsed at application layer

### 5. **Widget Zones as Comma-Separated String**
- Flexible storage for multiple widget zones
- Example: "productdetails_before_pictures,productbox_addinfo"

### 6. **Cents Override**
- Nullable integer (0-99)
- Applied during price calculation for psychological pricing
- Example: DiscountedPrice = 24.73 ? 24.99 (if CentsOverride = 99)

---

## Compliance with nopCommerce 4.90 Standards

? All entities inherit from `BaseEntity`
? Fluent Migration using `FluentMigrator`
? Entity builders extend `NopEntityBuilder<T>`
? Foreign keys defined using `ForeignKey<T>()` extension
? Migration uses `Create.TableFor<T>()` pattern
? Auto-reversing migration support
? Plugin namespace follows convention: `NopStation.Plugin.Widgets.SalesCampaigns`
? UTC datetime fields for timezone independence
? Partial classes for extensibility

---

## Next Steps

1. ? Domain Models Created
2. ? Entity Builders Created
3. ? Migration File Created
4. ? Service Layer (CampaignService, ConditionEvaluationService)
5. ? Repository Pattern Implementation
6. ? Admin Controllers and Views
7. ? Scheduled Task for Price Application/Rollback
8. ? Countdown Timer Widget Component
9. ? Plugin Integration (Mega Menu, Ajax Filters, Product Ribbons)
10. ? Localization Resources

---

## Files Created

```
Plugins/NopStation.Plugin.Widgets.SalesCampaigns/
??? Domain/
?   ??? Campaign.cs
?   ??? CampaignCondition.cs
?   ??? CampaignProductOverride.cs
?   ??? ConditionType.cs
?   ??? ComparisonOperator.cs
?   ??? DiscountType.cs
?   ??? SchedulePattern.cs
??? Data/
    ??? SalesCampaignsSchemaMigration.cs
    ??? Mapping/
        ??? CampaignBuilder.cs
        ??? CampaignConditionBuilder.cs
        ??? CampaignProductOverrideBuilder.cs
```

---

**Schema Design Version**: 1.0
**Last Updated**: 2024-01-15
**Compliant with**: nopCommerce 4.90 / Requirements v1.0 (Sections 6.1-6.3)

using AutoMapper;
using Nop.Core.Infrastructure.Mapper;
using NopStation.Plugin.Widgets.SalesCampaigns.Domain;
using NopStation.Plugin.Widgets.SalesCampaigns.Models;

namespace NopStation.Plugin.Widgets.SalesCampaigns.Infrastructure.Mapper;

/// <summary>
/// AutoMapper configuration for plugin models
/// </summary>
public class MapperConfiguration : Profile, IOrderedMapperProfile
{
    public MapperConfiguration()
    {
        CreateMap<Campaign, CampaignModel>()
            .ForMember(model => model.SelectedWidgetZones, options => options.Ignore())
            .ForMember(model => model.AvailableCategories, options => options.Ignore())
            .ForMember(model => model.AvailableDiscountTypes, options => options.Ignore())
            .ForMember(model => model.AvailableSchedulePatterns, options => options.Ignore())
            .ForMember(model => model.SelectedScheduleDays, options => options.Ignore())
            .ForMember(model => model.AvailableScheduleDays, options => options.Ignore())
            .ForMember(model => model.AvailableWidgetZones, options => options.Ignore());

        CreateMap<CampaignModel, Campaign>()
            .ForMember(entity => entity.WidgetZones, options => options.Ignore());
    }

    public int Order => 1;
}

using Mapster;
using NearMiss.Reporting.Features.Categories.Domain;
using NearMiss.Reporting.Features.Categories.DTOs;

namespace NearMiss.Reporting.Features.Categories.Mappings;

public static class CategoryMappings
{
    public static void Configure()
    {
        TypeAdapterConfig<IncidentCategory, CategoryResponse>
            .NewConfig()
            .Map(dest => dest.IncidentCount, src => 0);

        TypeAdapterConfig<CreateCategoryRequest, IncidentCategory>
            .NewConfig()
            .ConstructUsing(src => new IncidentCategory(
                src.Name,
                src.Description,
                src.Color,
                src.Icon,
                src.DisplayOrder));

        TypeAdapterConfig<(IncidentCategory category, int incidentCount), CategoryResponse>
            .NewConfig()
            .Map(dest => dest.Id, src => src.category.Id)
            .Map(dest => dest.Name, src => src.category.Name)
            .Map(dest => dest.Description, src => src.category.Description)
            .Map(dest => dest.Color, src => src.category.Color)
            .Map(dest => dest.Icon, src => src.category.Icon)
            .Map(dest => dest.DisplayOrder, src => src.category.DisplayOrder)
            .Map(dest => dest.IsActive, src => src.category.IsActive)
            .Map(dest => dest.IncidentCount, src => src.incidentCount);
    }
}

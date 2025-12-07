using Mapster;
using RealState.Common.DTOs.Properties;
using RealState.Common.DTOs.PropertyImages;
using RealState.Common.DTOs.PropertyTrace;
using RealState.Common.Entities;

namespace RealState.Common.Mappers;

public static class MapsterConfig
{
    public static void RegisterMappings()
    {
        ConfigMappingProperty();
        ConfigMappingPropertyImage();
        ConfigMappingPropertyTrace();
    }

    private static void ConfigMappingProperty()
    {
        // CREATE a ENTITY
        TypeAdapterConfig<CreatePropertyDTO, PropertyEntity>
            .NewConfig()
            .Map(dest => dest.IdOwner, src => src.IdOwner)
            .Map(dest => dest.Name, src => src.Name)
            .Map(dest => dest.Address, src => src.Address)
            .Map(dest => dest.Price, src => src.Price)
            .Map(dest => dest.CodeInternal, src => src.CodeInternal)
            .Map(dest => dest.Year, src => src.Year)
            .Map(dest => dest.Description, src => src.Description)
            .Map(dest => dest.Area, src => src.Area)
            .Map(dest => dest.Rooms, src => src.Rooms)
            .Map(dest => dest.Bathrooms, src => src.Bathrooms);

        // UPDATE a ENTITY
        TypeAdapterConfig<UpdatePropertyDTO, PropertyEntity>
            .NewConfig()
            .Ignore(dest => dest.IdOwner)
            .Ignore(dest => dest.CodeInternal)
            .Map(dest => dest.IdProperty, src => src.IdProperty);

        // ENTITY a DTO
        TypeAdapterConfig<PropertyEntity, PropertyDTO>
            .NewConfig()
            .Map(dest => dest.OwnerFullName,
                src => src.Owner != null
                    ? $"{src.Owner.Name} {src.Owner.LastName}".Trim()
                    : "")
            .Map(dest => dest.Images, src => src.Images)
            .Map(dest => dest.Traces, src => src.Traces);
    }

    private static void ConfigMappingPropertyImage()
    {
        TypeAdapterConfig<PropertyImageEntity, PropertyImageDTO>
            .NewConfig();
    }

    private static void ConfigMappingPropertyTrace()
    {
        // ADD a ENTITY
        TypeAdapterConfig<AddTraceDTO, PropertyTraceEntity>
            .NewConfig()
            .Map(dest => dest.IdProperty, src => src.IdProperty);

        // ENTITY a DTO
        TypeAdapterConfig<PropertyTraceEntity, PropertyTraceDTO>
            .NewConfig();
    }
}
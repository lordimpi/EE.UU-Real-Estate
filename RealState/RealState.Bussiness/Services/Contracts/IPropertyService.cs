using RealState.Common.DTOs.Properties;

namespace RealState.Bussiness.Services.Contracts;

public interface IPropertyService
{
    Task<IEnumerable<PropertyDTO>> GetAllAsync();
    Task<PropertyDTO?> GetByIdAsync(int id);
    Task<bool> CreateAsync(CreatePropertyDTO dto);
    Task<bool> UpdateAsync(UpdatePropertyDTO dto);
    Task<bool> ChangePriceAsync(ChangePriceDTO dto);

    IQueryable<PropertyDTO> Query();
}
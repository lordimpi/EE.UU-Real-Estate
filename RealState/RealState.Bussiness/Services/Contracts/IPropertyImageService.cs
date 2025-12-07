using RealState.Common.DTOs.PropertyImages;

namespace RealState.Bussiness.Services.Contracts;

public interface IPropertyImageService
{
    Task<bool> AddImageAsync(AddImageDTO dto);
    Task<bool> DeleteAsync(int id);
}
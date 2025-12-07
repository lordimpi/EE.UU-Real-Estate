using RealState.Common.Entities;

namespace RealState.DataAccess.Repositories.Contracts;

public interface IPropertyImageRepository
{
    Task<PropertyImageEntity?> GetByIdAsync(int id);
    Task<IEnumerable<PropertyImageEntity>> GetByPropertyIdAsync(int propertyId);

    Task<bool> AddAsync(PropertyImageEntity entity);
    Task<bool> DeleteAsync(PropertyImageEntity entity);
    Task<bool> UpdateAsync(PropertyImageEntity entity);
}
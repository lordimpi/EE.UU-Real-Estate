using RealState.Common.Entities;

namespace RealState.DataAccess.Repositories.Contracts;

public interface IPropertyRepository
{
    Task<PropertyEntity?> GetByIdAsync(int id);
    Task<PropertyEntity?> GetWithRelationsAsync(int id);
    Task<IEnumerable<PropertyEntity>> GetAllAsync();

    Task<bool> AddAsync(PropertyEntity entity);
    Task<bool> UpdateAsync(PropertyEntity entity);
    Task<bool> DeleteAsync(PropertyEntity entity);

    IQueryable<PropertyEntity> QueryAll();
}
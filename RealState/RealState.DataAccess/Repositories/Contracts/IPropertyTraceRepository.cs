using RealState.Common.Entities;

namespace RealState.DataAccess.Repositories.Contracts;

public interface IPropertyTraceRepository
{
    Task<PropertyTraceEntity?> GetByIdAsync(int id);
    Task<IEnumerable<PropertyTraceEntity>> GetByPropertyIdAsync(int propertyId);

    Task<bool> AddAsync(PropertyTraceEntity entity);
    Task<bool> UpdateAsync(PropertyTraceEntity entity);
    Task<bool> DeleteAsync(PropertyTraceEntity entity);
}
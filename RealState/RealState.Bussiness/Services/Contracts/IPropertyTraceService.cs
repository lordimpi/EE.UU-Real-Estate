using RealState.Common.DTOs.PropertyTrace;

namespace RealState.Bussiness.Services.Contracts;

public interface IPropertyTraceService
{
    Task<bool> AddTraceAsync(AddTraceDTO dto);
    Task<IEnumerable<PropertyTraceDTO>> GetByPropertyIdAsync(int propertyId);
}
using Mapster;
using RealState.Bussiness.Services.Contracts;
using RealState.Common.DTOs.PropertyTrace;
using RealState.Common.Entities;
using RealState.DataAccess.UnitOfWork;

namespace RealState.Bussiness.Services.Implementations;

public class PropertyTraceService : IPropertyTraceService
{
    private readonly IUnitOfWork _uow;

    public PropertyTraceService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<bool> AddTraceAsync(AddTraceDTO dto)
    {
        var property = await _uow.PropertyRepository.GetByIdAsync(dto.IdProperty);
        if (property is null)
        {
            return false;
        }

        var entity = dto.Adapt<PropertyTraceEntity>();
        entity.DateSale = DateTime.UtcNow;
        entity.CreatedBy = dto.CreatedBy;

        await _uow.BeginTransactionAsync();
        try
        {
            await _uow.PropertyTraceRepository.AddAsync(entity);
            var saved = await _uow.SaveChangesAsync() > 0;

            if (!saved)
            {
                await _uow.RollbackAsync();
                return false;
            }

            await _uow.CommitAsync();
            return true;
        }
        catch
        {
            await _uow.RollbackAsync();
            throw;
        }
    }

    public async Task<IEnumerable<PropertyTraceDTO>> GetByPropertyIdAsync(int propertyId)
    {
        var traces = await _uow.PropertyTraceRepository.GetByPropertyIdAsync(propertyId);
        return traces.Adapt<IEnumerable<PropertyTraceDTO>>();
    }
}

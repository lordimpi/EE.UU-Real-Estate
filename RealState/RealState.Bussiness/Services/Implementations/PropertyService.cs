using Mapster;
using RealState.Bussiness.Services.Contracts;
using RealState.Common.DTOs.Properties;
using RealState.Common.Entities;
using RealState.DataAccess.UnitOfWork;

namespace RealState.Bussiness.Services.Implementations;

public class PropertyService : IPropertyService
{
    private readonly IUnitOfWork _uow;

    public PropertyService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public IQueryable<PropertyDTO> Query()
    {
        return _uow.PropertyRepository.QueryAll()
            .ProjectToType<PropertyDTO>();
    }

    public async Task<bool> CreateAsync(CreatePropertyDTO dto)
    {
        var entity = dto.Adapt<PropertyEntity>();
        entity.CreatedBy = dto.CreateBy;

        await _uow.BeginTransactionAsync();
        try
        {
            await _uow.PropertyRepository.AddAsync(entity);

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

    public async Task<bool> UpdateAsync(UpdatePropertyDTO dto)
    {
        await _uow.BeginTransactionAsync();

        try
        {
            var entity = await _uow.PropertyRepository.GetByIdAsync(dto.IdProperty);
            if (entity is null)
            {
                await _uow.RollbackAsync();
                return false;
            }

            dto.Adapt(entity);

            var updated = await _uow.PropertyRepository.UpdateAsync(entity);
            if (!updated)
            {
                await _uow.RollbackAsync();
                return false;
            }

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

    public async Task<bool> ChangePriceAsync(ChangePriceDTO dto)
    {
        var entity = await _uow.PropertyRepository.GetByIdAsync(dto.IdProperty);
        if (entity is null) return false;

        entity.Price = dto.NewPrice;
        entity.ModifiedBy = dto.ModifyBy;

        await _uow.BeginTransactionAsync();
        try
        {
            await _uow.PropertyRepository.UpdateAsync(entity);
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

    public async Task<PropertyDTO?> GetByIdAsync(int id)
    {
        var entity = await _uow.PropertyRepository.GetWithRelationsAsync(id);
        return entity is null ? null : entity.Adapt<PropertyDTO>();
    }

    public async Task<IEnumerable<PropertyDTO>> GetAllAsync()
    {
        var list = await _uow.PropertyRepository.GetAllAsync();
        return list.Adapt<IEnumerable<PropertyDTO>>();
    }
}
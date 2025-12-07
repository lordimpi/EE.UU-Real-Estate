using RealState.Bussiness.Services.Contracts;
using RealState.Common.Configurations;
using RealState.Common.DTOs.PropertyImages;
using RealState.Common.Entities;
using RealState.Common.Enums;
using RealState.Common.IOptionPattern;
using RealState.Common.Utilities.Files.Azure;
using RealState.Common.Utilities.Files.Local;
using RealState.DataAccess.UnitOfWork;

namespace RealState.Bussiness.Services.Implementations;

public class PropertyImageService : IPropertyImageService
{
    private readonly IUnitOfWork _uow;
    private readonly IAlmacenadorArchivosLocal _almacenadorArchivosLocal;
    private readonly IAlmacenadorArchivosAzure _almacenadorArchivosAzure;
    private readonly string _contenedor = "properties";
    private readonly bool _isBlob;

    public PropertyImageService(IUnitOfWork uow, IAlmacenadorArchivosLocal almacenadorArchivosLocal, IAlmacenadorArchivosAzure almacenadorArchivosAzure, IGenericOptionsService<FileConfiguration> dbOptionsService)
    {
        _uow = uow;
        _almacenadorArchivosLocal = almacenadorArchivosLocal;
        _almacenadorArchivosAzure = almacenadorArchivosAzure;
        _isBlob = Convert.ToBoolean(dbOptionsService.GetSnapshotOptions().Blob);
    }

    public async Task<bool> AddImageAsync(AddImageDTO dto)
    {
        string? fileUrl = null;

        if (dto.File is not null)
        {

            if (_isBlob)
            {
                fileUrl = await _almacenadorArchivosAzure.Almacenar(_contenedor, dto.File);
            }
            else
            {
                fileUrl = await _almacenadorArchivosLocal.Almacenar(_contenedor, dto.File);
            }
        }

        var entity = new PropertyImageEntity
        {
            IdProperty = dto.IdProperty,
            File = fileUrl ?? "",
            Order = dto.Order,
            Enabled = true,
            Status = Status.Active,
            CreatedBy = dto.CreatedBy,
        };

        await _uow.BeginTransactionAsync();
        try
        {
            await _uow.PropertyImageRepository.AddAsync(entity);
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

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _uow.PropertyImageRepository.GetByIdAsync(id);
        if (entity is null) return false;

        await _uow.BeginTransactionAsync();
        try
        {
            await _uow.PropertyImageRepository.DeleteAsync(entity);
            var saved = await _uow.SaveChangesAsync() > 0;

            if (!saved)
            {
                await _uow.RollbackAsync();
                return false;
            }

            await _uow.CommitAsync();

            if (!string.IsNullOrEmpty(entity.File))
            {

                if (_isBlob)
                {
                    await _almacenadorArchivosAzure.Borrar(entity.File, _contenedor);
                }
                else
                {
                    await _almacenadorArchivosLocal.Borrar(entity.File, _contenedor);
                }
            }

            return true;
        }
        catch
        {
            await _uow.RollbackAsync();
            throw;
        }
    }
}
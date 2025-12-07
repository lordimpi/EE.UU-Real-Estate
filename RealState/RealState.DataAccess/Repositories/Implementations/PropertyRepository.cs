using Microsoft.EntityFrameworkCore;
using RealState.Common.Entities;
using RealState.Common.Enums;
using RealState.DataAccess.Data;
using RealState.DataAccess.Repositories.Contracts;

namespace RealState.DataAccess.Repositories.Implementations;

public class PropertyRepository : IPropertyRepository
{
    private readonly AppDbContext _context;

    public PropertyRepository(AppDbContext context)
    {
        _context = context;
    }

    public IQueryable<PropertyEntity> QueryAll()
    {
        return _context.Properties
            .Where(x => x.Status == Status.Active)
            .Include(x => x.Owner)
            .Include(x => x.Images)
            .Include(x => x.Traces)
            .AsNoTracking()
            .AsQueryable();
    }
    public async Task<PropertyEntity?> GetByIdAsync(int id)
        => await _context.Properties.FindAsync(id);

    public async Task<PropertyEntity?> GetWithRelationsAsync(int id)
        => await _context.Properties
            .Include(p => p.Images)
            .Include(p => p.Traces)
            .Include(p => p.Owner)
            .FirstOrDefaultAsync(p => p.IdProperty == id);

    public async Task<IEnumerable<PropertyEntity>> GetAllAsync()
        => await _context.Properties
            .AsNoTracking()
            .Include(p => p.Owner)
            .Include(p => p.Images)
            .Include(p => p.Traces)
            .ToListAsync();

    public async Task<bool> AddAsync(PropertyEntity entity)
    {
        if (entity is null)
            return false;

        await _context.Properties.AddAsync(entity);
        return true;
    }

    public async Task<bool> UpdateAsync(PropertyEntity entity)
    {
        if (entity is null)
            return false;

        _context.Properties.Update(entity);
        return true;
    }

    public async Task<bool> DeleteAsync(PropertyEntity entity)
    {
        if (entity is null)
            return false;

        entity.Status = Status.Inactive;
        entity.ModifiedAt = DateTime.UtcNow;
        entity.ModifiedBy = entity.ModifiedBy;

        _context.Properties.Update(entity);
        return true;
    }
}


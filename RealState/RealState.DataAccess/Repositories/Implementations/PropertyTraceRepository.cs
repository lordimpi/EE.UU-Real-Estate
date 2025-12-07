using Microsoft.EntityFrameworkCore;
using RealState.Common.Entities;
using RealState.Common.Enums;
using RealState.DataAccess.Data;
using RealState.DataAccess.Repositories.Contracts;

namespace RealState.DataAccess.Repositories.Implementations;

public class PropertyTraceRepository : IPropertyTraceRepository
{
    private readonly AppDbContext _context;

    public PropertyTraceRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PropertyTraceEntity?> GetByIdAsync(int id)
        => await _context.PropertyTraces.FindAsync(id);

    public async Task<IEnumerable<PropertyTraceEntity>> GetByPropertyIdAsync(int propertyId)
        => await _context.PropertyTraces
            .Where(t => t.IdProperty == propertyId)
            .OrderByDescending(t => t.DateSale)
            .AsNoTracking()
            .ToListAsync();

    public async Task<bool> AddAsync(PropertyTraceEntity entity)
    {
        if (entity is null)
            return false;

        await _context.PropertyTraces.AddAsync(entity);
        return true;
    }

    public async Task<bool> UpdateAsync(PropertyTraceEntity entity)
    {
        if (entity is null)
            return false;

        _context.PropertyTraces.Update(entity);
        return true;
    }

    public async Task<bool> DeleteAsync(PropertyTraceEntity entity)
    {
        if (entity is null)
            return false;

        entity.Status = Status.Inactive;
        entity.ModifiedAt = DateTime.UtcNow;
        entity.ModifiedBy = entity.ModifiedBy;

        _context.PropertyTraces.Update(entity);
        return true;
    }
}
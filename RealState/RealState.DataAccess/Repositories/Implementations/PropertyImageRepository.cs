using Microsoft.EntityFrameworkCore;
using RealState.Common.Entities;
using RealState.DataAccess.Data;
using RealState.DataAccess.Repositories.Contracts;

namespace RealState.DataAccess.Repositories.Implementations;

public class PropertyImageRepository : IPropertyImageRepository
{
    private readonly AppDbContext _context;

    public PropertyImageRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PropertyImageEntity?> GetByIdAsync(int id)
        => await _context.PropertyImages.FindAsync(id);

    public async Task<IEnumerable<PropertyImageEntity>> GetByPropertyIdAsync(int propertyId)
        => await _context.PropertyImages
            .Where(i => i.IdProperty == propertyId)
            .OrderBy(i => i.Order)
            .AsNoTracking()
            .ToListAsync();

    public async Task<bool> AddAsync(PropertyImageEntity entity)
    {
        if (entity is null)
            return false;

        await _context.PropertyImages.AddAsync(entity);
        return true;
    }

    public async Task<bool> UpdateAsync(PropertyImageEntity entity)
    {
        if (entity is null)
            return false;

        _context.PropertyImages.Update(entity);
        return true;
    }

    public async Task<bool> DeleteAsync(PropertyImageEntity entity)
    {
        if (entity is null)
            return false;

        _context.PropertyImages.Remove(entity);
        return true;
    }
}
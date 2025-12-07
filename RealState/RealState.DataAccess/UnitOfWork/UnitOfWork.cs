using Microsoft.EntityFrameworkCore.Storage;
using RealState.DataAccess.Data;
using RealState.DataAccess.Repositories.Contracts;

namespace RealState.DataAccess.UnitOfWork;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    private IDbContextTransaction? _currentTransaction;

    public IPropertyRepository PropertyRepository { get; }

    public IPropertyImageRepository PropertyImageRepository { get; }

    public IPropertyTraceRepository PropertyTraceRepository { get; }

    public UnitOfWork(AppDbContext context, IPropertyRepository propertyRepository, IPropertyImageRepository propertyImageRepository, IPropertyTraceRepository propertyTraceRepository)
    {
        _context = context;
        PropertyRepository = propertyRepository;
        PropertyImageRepository = propertyImageRepository;
        PropertyTraceRepository = propertyTraceRepository;
    }


    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public async Task BeginTransactionAsync()
    {
        _currentTransaction ??= await _context.Database.BeginTransactionAsync();
    }

    public async Task CommitAsync()
    {
        if (_currentTransaction != null)
        {
            await _currentTransaction.CommitAsync();
            await _currentTransaction.DisposeAsync();
            _currentTransaction = null;
        }
    }

    public async Task RollbackAsync()
    {
        if (_currentTransaction != null)
        {
            await _currentTransaction.RollbackAsync();
            await _currentTransaction.DisposeAsync();
            _currentTransaction = null;
        }
    }

    public void Dispose()
    {
        _currentTransaction?.Dispose();
        _context?.Dispose();
        GC.SuppressFinalize(this);
    }
}

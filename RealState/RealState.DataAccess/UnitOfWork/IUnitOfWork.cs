using RealState.DataAccess.Repositories.Contracts;

namespace RealState.DataAccess.UnitOfWork;

public interface IUnitOfWork : IDisposable
{
    public IPropertyRepository PropertyRepository { get; }
    public IPropertyImageRepository PropertyImageRepository { get; }
    public IPropertyTraceRepository PropertyTraceRepository { get; }

    Task<int> SaveChangesAsync();
    Task BeginTransactionAsync();
    Task CommitAsync();
    Task RollbackAsync();
}
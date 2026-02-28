namespace WpfMvvmDemo.Repositories;

/// <summary>
/// Unit of Work: coordina múltiples repositorios y garantiza que todas las
/// operaciones se confirmen o reviertan juntas en una sola transacción.
/// </summary>
public interface IUnitOfWork : IDisposable
{
    IProductRepository Products { get; }
    Task<int> SaveChangesAsync();
}

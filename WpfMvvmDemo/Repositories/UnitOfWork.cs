using WpfMvvmDemo.Data;

namespace WpfMvvmDemo.Repositories;

/// <summary>
/// Implementación concreta del Unit of Work.
/// Todos los repositorios comparten el mismo DbContext,
/// garantizando que sean parte de la misma transacción.
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    private IProductRepository? _products;

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
    }

    // Lazy initialization: el repo se crea sólo cuando se accede por primera vez
    public IProductRepository Products
        => _products ??= new ProductRepository(_context);

    public async Task<int> SaveChangesAsync()
        => await _context.SaveChangesAsync();

    public void Dispose()
        => _context.Dispose();
}

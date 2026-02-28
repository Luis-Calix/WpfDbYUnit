using WpfMvvmDemo.Models;

namespace WpfMvvmDemo.Repositories;

/// <summary>
/// Repositorio específico de productos con métodos adicionales de dominio.
/// </summary>
public interface IProductRepository : IRepository<Product>
{
    Task<IEnumerable<Product>> GetByCategoryAsync(string category);
    Task<IEnumerable<Product>> SearchByNameAsync(string name);
    Task<IEnumerable<string>> GetCategoriesAsync();
}

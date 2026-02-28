using Microsoft.EntityFrameworkCore;
using WpfMvvmDemo.Data;
using WpfMvvmDemo.Models;

namespace WpfMvvmDemo.Repositories;

public class ProductRepository : Repository<Product>, IProductRepository
{
    public ProductRepository(AppDbContext context) : base(context) { }

    public async Task<IEnumerable<Product>> GetByCategoryAsync(string category)
        => await _dbSet.Where(p => p.Category == category).ToListAsync();

    public async Task<IEnumerable<Product>> SearchByNameAsync(string name)
        => await _dbSet.Where(p => p.Name.Contains(name)).ToListAsync();

    public async Task<IEnumerable<string>> GetCategoriesAsync()
        => await _dbSet.Select(p => p.Category).Distinct().ToListAsync();
}

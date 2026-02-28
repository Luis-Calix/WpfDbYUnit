using System.Collections.ObjectModel;
using System.Windows.Input;
using WpfMvvmDemo.Data;
using WpfMvvmDemo.Helpers;
using WpfMvvmDemo.Models;

namespace WpfMvvmDemo.ViewModels;

/// <summary>
/// Enfoque 1: ViewModel que usa el DbContext DIRECTAMENTE.
/// Más simple, ideal para prototipos o pantallas pequeñas.
/// </summary>
public class DirectDbContextViewModel : ViewModelBase
{
    // ─── Fields ───────────────────────────────────────────────────────────────
    private string _searchText = string.Empty;
    private Product? _selectedProduct;
    private string _statusMessage = "Listo.";
    private bool _isBusy;

    // ─── Properties ───────────────────────────────────────────────────────────
    public ObservableCollection<Product> Products { get; } = new();

    public string SearchText
    {
        get => _searchText;
        set { SetProperty(ref _searchText, value); }
    }

    public Product? SelectedProduct
    {
        get => _selectedProduct;
        set { SetProperty(ref _selectedProduct, value); }
    }

    public string StatusMessage
    {
        get => _statusMessage;
        set => SetProperty(ref _statusMessage, value);
    }

    public bool IsBusy
    {
        get => _isBusy;
        set => SetProperty(ref _isBusy, value);
    }

    // ─── Commands ─────────────────────────────────────────────────────────────
    public ICommand LoadCommand      { get; }
    public ICommand SearchCommand    { get; }
    public ICommand AddSampleCommand { get; }
    public ICommand DeleteCommand    { get; }

    // ─── Constructor ──────────────────────────────────────────────────────────
    public DirectDbContextViewModel()
    {
        LoadCommand      = new RelayCommand(LoadProductsAsync);
        SearchCommand    = new RelayCommand(SearchProductsAsync);
        AddSampleCommand = new RelayCommand(AddSampleProductAsync);
        DeleteCommand    = new RelayCommand(DeleteSelectedAsync, () => SelectedProduct != null);
    }

    // ─── Handlers ─────────────────────────────────────────────────────────────

    /// <summary>Carga todos los productos usando DbContext directo.</summary>
    private async Task LoadProductsAsync()
    {
        IsBusy = true;
        StatusMessage = "Cargando...";
        try
        {
            // Creamos un nuevo contexto por operación (short-lived)
            using var db = new AppDbContext();
            await db.Database.EnsureCreatedAsync();

            var list = db.Products.ToList();   // sync query dentro de async method
            Products.Clear();
            foreach (var p in list) Products.Add(p);
            StatusMessage = $"{Products.Count} productos cargados.";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error: {ex.Message}";
        }
        finally { IsBusy = false; }
    }

    private async Task SearchProductsAsync()
    {
        IsBusy = true;
        try
        {
            using var db = new AppDbContext();
            var query = string.IsNullOrWhiteSpace(SearchText)
                ? db.Products.ToList()
                : db.Products.Where(p => p.Name.Contains(SearchText)).ToList();

            Products.Clear();
            foreach (var p in query) Products.Add(p);
            StatusMessage = $"{Products.Count} resultados para '{SearchText}'.";
        }
        catch (Exception ex) { StatusMessage = $"Error: {ex.Message}"; }
        finally { IsBusy = false; }
    }

    private async Task AddSampleProductAsync()
    {
        IsBusy = true;
        try
        {
            using var db = new AppDbContext();
            var newProduct = new Product
            {
                Name     = $"Producto {DateTime.Now:HHmmss}",
                Price    = Random.Shared.Next(10, 500),
                Stock    = Random.Shared.Next(1, 100),
                Category = "New"
            };
            db.Products.Add(newProduct);
            await db.SaveChangesAsync();
            StatusMessage = $"Producto '{newProduct.Name}' agregado.";
            await LoadProductsAsync();
        }
        catch (Exception ex) { StatusMessage = $"Error: {ex.Message}"; }
        finally { IsBusy = false; }
    }

    private async Task DeleteSelectedAsync()
    {
        if (SelectedProduct == null) return;
        IsBusy = true;
        try
        {
            using var db = new AppDbContext();
            var entity = await db.Products.FindAsync(SelectedProduct.Id);
            if (entity != null)
            {
                db.Products.Remove(entity);
                await db.SaveChangesAsync();
                StatusMessage = $"Producto '{entity.Name}' eliminado.";
                await LoadProductsAsync();
            }
        }
        catch (Exception ex) { StatusMessage = $"Error: {ex.Message}"; }
        finally { IsBusy = false; }
    }
}

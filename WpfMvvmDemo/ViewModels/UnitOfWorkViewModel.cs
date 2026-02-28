using System.Collections.ObjectModel;
using System.Windows.Input;
using WpfMvvmDemo.Data;
using WpfMvvmDemo.Helpers;
using WpfMvvmDemo.Models;
using WpfMvvmDemo.Repositories;

namespace WpfMvvmDemo.ViewModels;

/// <summary>
/// Enfoque 2: ViewModel que usa el patrón Repository + Unit of Work.
/// Más testeable: los repositorios pueden ser mockeados fácilmente.
/// La lógica de acceso a datos queda encapsulada fuera del ViewModel.
/// </summary>
public class UnitOfWorkViewModel : ViewModelBase
{
    // ─── Fields ───────────────────────────────────────────────────────────────
    private string _searchText = string.Empty;
    private Product? _selectedProduct;
    private string _statusMessage = "Listo.";
    private bool _isBusy;
    private ObservableCollection<string> _categories = new();
    private string? _selectedCategory;

    // Form fields
    private string _formName    = string.Empty;
    private decimal _formPrice  = 0;
    private int _formStock      = 0;
    private string _formCategory = string.Empty;

    // ─── Properties ───────────────────────────────────────────────────────────
    public ObservableCollection<Product> Products { get; } = new();
    public ObservableCollection<string> Categories => _categories;

    public string SearchText     { get => _searchText;        set => SetProperty(ref _searchText, value); }
    public Product? SelectedProduct { get => _selectedProduct; set { SetProperty(ref _selectedProduct, value); FillForm(value); } }
    public string StatusMessage  { get => _statusMessage;     set => SetProperty(ref _statusMessage, value); }
    public bool IsBusy           { get => _isBusy;            set => SetProperty(ref _isBusy, value); }
    public string? SelectedCategory { get => _selectedCategory; set => SetProperty(ref _selectedCategory, value); }

    // Form
    public string FormName     { get => _formName;     set => SetProperty(ref _formName, value); }
    public decimal FormPrice   { get => _formPrice;    set => SetProperty(ref _formPrice, value); }
    public int FormStock       { get => _formStock;    set => SetProperty(ref _formStock, value); }
    public string FormCategory { get => _formCategory; set => SetProperty(ref _formCategory, value); }

    // ─── Commands ─────────────────────────────────────────────────────────────
    public ICommand LoadCommand         { get; }
    public ICommand SearchCommand       { get; }
    public ICommand FilterByCatCommand  { get; }
    public ICommand SaveCommand         { get; }
    public ICommand DeleteCommand       { get; }
    public ICommand ClearFormCommand    { get; }

    // ─── Constructor ──────────────────────────────────────────────────────────
    public UnitOfWorkViewModel()
    {
        LoadCommand        = new RelayCommand(LoadAsync);
        SearchCommand      = new RelayCommand(SearchAsync);
        FilterByCatCommand = new RelayCommand(FilterByCategoryAsync);
        SaveCommand        = new RelayCommand(SaveAsync);
        DeleteCommand      = new RelayCommand(DeleteAsync, () => SelectedProduct != null);
        ClearFormCommand   = new RelayCommand(() => { ClearForm(); return Task.CompletedTask; });
    }

    // ─── Handlers ─────────────────────────────────────────────────────────────

    private async Task LoadAsync()
    {
        IsBusy = true;
        StatusMessage = "Cargando...";
        try
        {
            using var uow = CreateUoW();
            var products   = await uow.Products.GetAllAsync();
            var categories = await uow.Products.GetCategoriesAsync();

            Products.Clear();
            foreach (var p in products) Products.Add(p);

            _categories.Clear();
            _categories.Add("(Todas)");
            foreach (var c in categories) _categories.Add(c);

            StatusMessage = $"{Products.Count} productos cargados.";
        }
        catch (Exception ex) { StatusMessage = $"Error: {ex.Message}"; }
        finally { IsBusy = false; }
    }

    private async Task SearchAsync()
    {
        if (string.IsNullOrWhiteSpace(SearchText)) { await LoadAsync(); return; }
        IsBusy = true;
        try
        {
            using var uow = CreateUoW();
            var results = await uow.Products.SearchByNameAsync(SearchText);
            Products.Clear();
            foreach (var p in results) Products.Add(p);
            StatusMessage = $"{Products.Count} resultados para '{SearchText}'.";
        }
        catch (Exception ex) { StatusMessage = $"Error: {ex.Message}"; }
        finally { IsBusy = false; }
    }

    private async Task FilterByCategoryAsync()
    {
        if (SelectedCategory == null || SelectedCategory == "(Todas)") { await LoadAsync(); return; }
        IsBusy = true;
        try
        {
            using var uow = CreateUoW();
            var results = await uow.Products.GetByCategoryAsync(SelectedCategory);
            Products.Clear();
            foreach (var p in results) Products.Add(p);
            StatusMessage = $"{Products.Count} productos en '{SelectedCategory}'.";
        }
        catch (Exception ex) { StatusMessage = $"Error: {ex.Message}"; }
        finally { IsBusy = false; }
    }

    /// <summary>
    /// Crear o actualizar producto.
    /// Demuestra que UoW garantiza que el SaveChanges cubra todo.
    /// </summary>
    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(FormName)) { StatusMessage = "El nombre es requerido."; return; }
        IsBusy = true;
        try
        {
            using var uow = CreateUoW();

            if (SelectedProduct == null)
            {
                // --- CREATE ---
                var newProd = new Product
                {
                    Name     = FormName,
                    Price    = FormPrice,
                    Stock    = FormStock,
                    Category = FormCategory
                };
                await uow.Products.AddAsync(newProd);
                await uow.SaveChangesAsync();
                StatusMessage = $"Producto '{newProd.Name}' creado (Id={newProd.Id}).";
            }
            else
            {
                // --- UPDATE ---
                var existing = await uow.Products.GetByIdAsync(SelectedProduct.Id);
                if (existing != null)
                {
                    existing.Name     = FormName;
                    existing.Price    = FormPrice;
                    existing.Stock    = FormStock;
                    existing.Category = FormCategory;
                    uow.Products.Update(existing);
                    await uow.SaveChangesAsync();
                    StatusMessage = $"Producto '{existing.Name}' actualizado.";
                }
            }

            ClearForm();
            await LoadAsync();
        }
        catch (Exception ex) { StatusMessage = $"Error: {ex.Message}"; }
        finally { IsBusy = false; }
    }

    private async Task DeleteAsync()
    {
        if (SelectedProduct == null) return;
        IsBusy = true;
        try
        {
            using var uow = CreateUoW();
            var entity = await uow.Products.GetByIdAsync(SelectedProduct.Id);
            if (entity != null)
            {
                uow.Products.Remove(entity);
                await uow.SaveChangesAsync();
                StatusMessage = $"Producto '{entity.Name}' eliminado.";
                ClearForm();
                await LoadAsync();
            }
        }
        catch (Exception ex) { StatusMessage = $"Error: {ex.Message}"; }
        finally { IsBusy = false; }
    }

    // ─── Helpers ──────────────────────────────────────────────────────────────

    /// <summary>Fábrica de UnitOfWork. En producción usarías DI aquí.</summary>
    private static IUnitOfWork CreateUoW() => new UnitOfWork(new AppDbContext());

    private void FillForm(Product? p)
    {
        FormName     = p?.Name     ?? string.Empty;
        FormPrice    = p?.Price    ?? 0;
        FormStock    = p?.Stock    ?? 0;
        FormCategory = p?.Category ?? string.Empty;
    }

    private void ClearForm()
    {
        SelectedProduct = null;
        FormName = FormCategory = string.Empty;
        FormPrice = 0;
        FormStock = 0;
    }
}

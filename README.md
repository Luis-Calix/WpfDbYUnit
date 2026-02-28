# WPF MVVM Demo — DbContext Directo vs Repository + Unit of Work

## Estructura del proyecto

```
WpfMvvmDemo/
├── Models/
│   └── Product.cs                      ← Entidad de dominio
│
├── Data/
│   └── AppDbContext.cs                  ← EF Core DbContext (SQLite)
│
├── Repositories/
│   ├── IRepository.cs                   ← Repositorio genérico (interfaz)
│   ├── Repository.cs                    ← Implementación genérica
│   ├── IProductRepository.cs            ← Repo específico (interfaz)
│   ├── ProductRepository.cs             ← Implementación con métodos de dominio
│   ├── IUnitOfWork.cs                   ← Unit of Work (interfaz)
│   └── UnitOfWork.cs                    ← Implementación del UoW
│
├── ViewModels/
│   ├── ViewModelBase.cs                 ← Base con INotifyPropertyChanged
│   ├── DirectDbContextViewModel.cs      ← Enfoque 1: DbContext directo
│   └── UnitOfWorkViewModel.cs           ← Enfoque 2: Repo + UoW
│
├── Views/
│   ├── DirectDbContextView.xaml         ← Vista del Enfoque 1
│   └── UnitOfWorkView.xaml              ← Vista del Enfoque 2
│
├── Helpers/
│   └── RelayCommand.cs                  ← ICommand async reutilizable
│
├── MainWindow.xaml                      ← TabControl con ambos enfoques
└── App.xaml / App.xaml.cs               ← Bootstrap + EnsureCreated
```

---

## Enfoque 1: DbContext Directo

```csharp
// El ViewModel crea y descarta el DbContext en cada operación
using var db = new AppDbContext();
var list = db.Products.Where(p => p.Name.Contains(search)).ToList();
```

**Cuándo usarlo:**
- Prototipos o pantallas simples
- CRUD básico sin lógica de negocio compleja
- Equipos pequeños que quieren menos capas

**Desventajas:**
- Difícil de testear (no se puede mockear el DbContext fácilmente)
- Lógica de acceso a datos mezclada en el ViewModel

---

## Enfoque 2: Repository + Unit of Work

```csharp
// El ViewModel sólo conoce interfaces
using var uow = CreateUoW();
var results = await uow.Products.SearchByNameAsync(searchText);
uow.Products.Update(entity);
await uow.SaveChangesAsync();   // Una sola transacción
```

**Cuándo usarlo:**
- Aplicaciones medianas/grandes
- Cuando necesitas testear los ViewModels con mocks
- Múltiples operaciones que deben ser atómicas
- Reutilización de queries entre ViewModels

**Ventajas:**
- `IUnitOfWork` e `IProductRepository` son fáciles de mockear en pruebas
- El `SaveChangesAsync` garantiza atomicidad
- La lógica de consultas vive en el repositorio, no en el ViewModel

---

## Cómo correr el proyecto

```bash
# Requisitos: .NET 8 SDK + Windows
dotnet restore
dotnet run --project WpfMvvmDemo
```

La base de datos SQLite (`products.db`) se crea automáticamente en el directorio
de ejecución con 4 productos de ejemplo.

---

## Paquetes NuGet utilizados

| Paquete | Versión | Para qué |
|---|---|---|
| `Microsoft.EntityFrameworkCore` | 8.0.0 | ORM principal |
| `Microsoft.EntityFrameworkCore.Sqlite` | 8.0.0 | Proveedor SQLite |
| `CommunityToolkit.Mvvm` | 8.2.2 | Opcional (no se usa activamente, pero disponible) |

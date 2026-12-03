using SQLite;
using Prueba.Models;

namespace Prueba.Data;

public class BaseDatos
{
    private readonly string _dbPath;
    private SQLiteAsyncConnection? _database;

    public BaseDatos(string dbPath)
    {
        _dbPath = dbPath;
    }

    private async Task Init()
    {
        if (_database is not null)
            return;

        _database = new SQLiteAsyncConnection(_dbPath);
        await _database.CreateTableAsync<Categoria>();
        await _database.CreateTableAsync<Producto>();
        await CargarDatosIniciales();
    }

    public async Task CargarDatosIniciales()
    {
        var categoriasCount = await _database!.Table<Categoria>().CountAsync();
        if (categoriasCount > 0)
            return;

        var catElectronica = new Categoria { Nombre = "Electrónica", Descripcion = "Dispositivos electrónicos", FechaCreacion = DateTime.Now };
        var catRopa = new Categoria { Nombre = "Ropa", Descripcion = "Prendas de vestir", FechaCreacion = DateTime.Now };
        var catAlimentos = new Categoria { Nombre = "Alimentos", Descripcion = "Productos alimenticios", FechaCreacion = DateTime.Now };

        await _database.InsertAsync(catElectronica);
        await _database.InsertAsync(catRopa);
        await _database.InsertAsync(catAlimentos);

        var productos = new[]
        {
            new Producto { CategoriaId = catElectronica.Id, Nombre = "Laptop", Descripcion = "Computadora portátil", Precio = 999.99m, Stock = 10, FechaCreacion = DateTime.Now },
            new Producto { CategoriaId = catElectronica.Id, Nombre = "Mouse", Descripcion = "Ratón inalámbrico", Precio = 29.99m, Stock = 50, FechaCreacion = DateTime.Now },
            new Producto { CategoriaId = catElectronica.Id, Nombre = "Teclado", Descripcion = "Teclado mecánico", Precio = 89.99m, Stock = 25, FechaCreacion = DateTime.Now },
            new Producto { CategoriaId = catRopa.Id, Nombre = "Camiseta", Descripcion = "Camiseta de algodón", Precio = 19.99m, Stock = 100, FechaCreacion = DateTime.Now },
            new Producto { CategoriaId = catRopa.Id, Nombre = "Pantalón", Descripcion = "Pantalón casual", Precio = 49.99m, Stock = 60, FechaCreacion = DateTime.Now },
            new Producto { CategoriaId = catAlimentos.Id, Nombre = "Café", Descripcion = "Café premium", Precio = 15.99m, Stock = 200, FechaCreacion = DateTime.Now },
            new Producto { CategoriaId = catAlimentos.Id, Nombre = "Chocolate", Descripcion = "Chocolate oscuro", Precio = 5.99m, Stock = 150, FechaCreacion = DateTime.Now }
        };

        foreach (var producto in productos)
        {
            await _database.InsertAsync(producto);
        }
    }

    public async Task<List<Categoria>> ObtenerCategorias()
    {
        await Init();
        return await _database!.Table<Categoria>().ToListAsync();
    }

    public async Task<List<Producto>> ObtenerProductosPorCategoria(int categoriaId)
    {
        await Init();
        return await _database!.Table<Producto>()
                              .Where(p => p.CategoriaId == categoriaId)
                              .ToListAsync();
    }

    public async Task<int> GuardarCategoria(Categoria categoria)
    {
        await Init();
        if (categoria.Id == 0)
            return await _database!.InsertAsync(categoria);
        return await _database!.UpdateAsync(categoria);
    }

    public async Task<int> EliminarCategoria(int id)
    {
        await Init();
        var productos = await ObtenerProductosPorCategoria(id);
        foreach (var producto in productos)
        {
            await _database!.DeleteAsync(producto);
        }
        return await _database!.DeleteAsync<Categoria>(id);
    }

    public async Task<int> GuardarProducto(Producto producto)
    {
        await Init();
        if (producto.Id == 0)
            return await _database!.InsertAsync(producto);
        return await _database!.UpdateAsync(producto);
    }

    public async Task<int> EliminarProducto(int id)
    {
        await Init();
        return await _database!.DeleteAsync<Producto>(id);
    }
}
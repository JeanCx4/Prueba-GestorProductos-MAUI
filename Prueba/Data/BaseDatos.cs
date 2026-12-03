using SQLite;
using Prueba.Models;

namespace Prueba.Data;

public class BaseDatos
{
    private SQLiteAsyncConnection? _database;

    public BaseDatos(string dbPath)
    {
        _database = new SQLiteAsyncConnection(dbPath);
    }

    private async Task Init()
    {
        if (_database?.TableMappings.Any(t => t.MappedType.Name == nameof(Categoria)) ?? false)
            return;

        await _database!.CreateTableAsync<Categoria>();
        await _database.CreateTableAsync<Producto>();
        await CargarDatosIniciales();
    }

    public async Task CargarDatosIniciales()
    {
        var categoriasCount = await _database!.Table<Categoria>().CountAsync();
        if (categoriasCount > 0)
            return;

        var categorias = new[]
        {
            new Categoria { Nombre = "Electrónica", Descripcion = "Dispositivos electrónicos", FechaCreacion = DateTime.Now },
            new Categoria { Nombre = "Ropa", Descripcion = "Prendas de vestir", FechaCreacion = DateTime.Now },
            new Categoria { Nombre = "Alimentos", Descripcion = "Productos alimenticios", FechaCreacion = DateTime.Now }
        };

        foreach (var categoria in categorias)
        {
            await _database.InsertAsync(categoria);
        }

        var productos = new[]
        {
            new Producto { CategoriaId = 1, Nombre = "Laptop", Descripcion = "Computadora portátil", Precio = 999.99m, Stock = 10, FechaCreacion = DateTime.Now },
            new Producto { CategoriaId = 1, Nombre = "Mouse", Descripcion = "Ratón inalámbrico", Precio = 29.99m, Stock = 50, FechaCreacion = DateTime.Now },
            new Producto { CategoriaId = 1, Nombre = "Teclado", Descripcion = "Teclado mecánico", Precio = 89.99m, Stock = 25, FechaCreacion = DateTime.Now },
            new Producto { CategoriaId = 2, Nombre = "Camiseta", Descripcion = "Camiseta de algodón", Precio = 19.99m, Stock = 100, FechaCreacion = DateTime.Now },
            new Producto { CategoriaId = 2, Nombre = "Pantalón", Descripcion = "Pantalón casual", Precio = 49.99m, Stock = 60, FechaCreacion = DateTime.Now },
            new Producto { CategoriaId = 3, Nombre = "Café", Descripcion = "Café premium", Precio = 15.99m, Stock = 200, FechaCreacion = DateTime.Now },
            new Producto { CategoriaId = 3, Nombre = "Chocolate", Descripcion = "Chocolate oscuro", Precio = 5.99m, Stock = 150, FechaCreacion = DateTime.Now }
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

    public async Task<Categoria?> ObtenerCategoriaPorId(int id)
    {
        await Init();
        return await _database!.Table<Categoria>().FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<List<Producto>> ObtenerProductosPorCategoria(int categoriaId)
    {
        await Init();
        return await _database!.Table<Producto>().Where(p => p.CategoriaId == categoriaId).ToListAsync();
    }

    public async Task<int> GuardarCategoria(Categoria categoria)
    {
        await Init();
        if (categoria.Id == 0)
            return await _database!.InsertAsync(categoria);
        else
            return await _database!.UpdateAsync(categoria);
    }

    public async Task<int> EliminarCategoria(int id)
    {
        await Init();
        var productos = await ObtenerProductosPorCategoria(id);
        foreach (var producto in productos)
        {
            await EliminarProducto(producto.Id);
        }
        return await _database!.DeleteAsync<Categoria>(id);
    }

    public async Task<int> GuardarProducto(Producto producto)
    {
        await Init();
        if (producto.Id == 0)
            return await _database!.InsertAsync(producto);
        else
            return await _database!.UpdateAsync(producto);
    }

    public async Task<int> EliminarProducto(int id)
    {
        await Init();
        return await _database!.DeleteAsync<Producto>(id);
    }
}

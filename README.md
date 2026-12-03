# Gestor de Productos y Categorías - .NET MAUI

## Descripción
Aplicación móvil desarrollada con **.NET MAUI** que implementa un patrón **Master-Detail** con dos tablas de base de datos SQLite:

1. **Categorías** - Tabla maestra que almacena las categorías de productos
2. **Productos** - Tabla de detalles que almacena los productos asociados a cada categoría

## Características

- ✅ Interfaz moderna y responsive
- ✅ Patrón Master-Detail implementado
- ✅ Base de datos SQLite con dos tablas relacionadas
- ✅ Datos iniciales pre-cargados
- ✅ Visualización de categorías y productos
- ✅ Binding de datos con MVVM
- ✅ Navegación entre páginas

## Estructura del Proyecto

```
Prueba/
├── Models/
│   ├── Categoria.cs          # Modelo de categoría
│   └── Producto.cs           # Modelo de producto
├── Data/
│   └── BaseDatos.cs          # Acceso a datos SQLite
├── ViewModels/
│   ├── CategoriasViewModel.cs    # ViewModel para categorías
│   └── ProductosViewModel.cs     # ViewModel para productos
├── Pages/
│   ├── CategoriasPage.xaml       # Página maestra
│   ├── CategoriasPage.xaml.cs
│   ├── ProductosPage.xaml        # Página de detalles
│   └── ProductosPage.xaml.cs
├── MainPage.xaml
├── MainPage.xaml.cs
├── App.xaml
├── App.xaml.cs
├── AppShell.xaml
├── MauiProgram.cs
└── Prueba.csproj
```

## Modelos de Datos

### Categoría
```csharp
public class Categoria
{
	public int Id { get; set; }
	public string? Nombre { get; set; }
	public string? Descripcion { get; set; }
	public DateTime FechaCreacion { get; set; }
}
```

### Producto
```csharp
public class Producto
{
	public int Id { get; set; }
	public int CategoriaId { get; set; }
	public string? Nombre { get; set; }
	public string? Descripcion { get; set; }
	public decimal Precio { get; set; }
	public int Stock { get; set; }
	public DateTime FechaCreacion { get; set; }
}
```

## Funcionalidades

### Página Principal (Categorías)
- Lista de todas las categorías disponibles
- Visualización de nombre y descripción de cada categoría
- Fecha de creación
- Selección de categoría para ver sus productos
- Botón para agregar nueva categoría (en desarrollo)

### Página de Detalles (Productos)
- Lista de productos de la categoría seleccionada
- Información detallada: nombre, descripción, precio y stock
- Fecha de creación
- Botón para agregar nuevo producto (en desarrollo)

## Datos Iniciales

La aplicación carga automáticamente datos de ejemplo:

### Categorías
1. Electrónica - Dispositivos electrónicos
2. Ropa - Prendas de vestir
3. Alimentos - Productos alimenticios

### Productos
- **Electrónica**: Laptop, Mouse, Teclado
- **Ropa**: Camiseta, Pantalón
- **Alimentos**: Café, Chocolate

## Tecnologías Utilizadas

- **.NET 11** - Framework
- **MAUI** - Cross-platform UI framework
- **SQLite** - Base de datos local
- **sqlite-net-pcl** - ORM para SQLite
- **MVVM** - Patrón de arquitectura

## Requisitos

- Visual Studio 2026 o superior
- .NET 11 SDK
- Extensiones de MAUI instaladas

## Compilación y Ejecución

1. Abrir la solución en Visual Studio
2. Compilar el proyecto
3. Ejecutar en el emulador o dispositivo

## Notas de Desarrollo

- El pattern MVVM se implementó con CommandBinding
- La navegación se realiza con Shell.Current
- La inyección de dependencias se configura en MauiProgram.cs
- La base de datos se inicializa automáticamente en la primera ejecución

## Autor
Desarrollo de aplicación MAUI con patrón Master-Detail

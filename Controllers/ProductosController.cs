using Microsoft.AspNetCore.Authorization;
using GlamApp.Data;
using GlamApp.Models;
using GlamApp.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GlamApp.Controllers;

[Authorize(Roles = "Admin,Supervisor,Operador")]
public class ProductosController : Controller
{
    private readonly AppDbContext _context;

    public ProductosController(AppDbContext context) => _context = context;

    public async Task<IActionResult> Index(int pagina = 1, string buscar = "")
    {
        const int tamanoPagina = 20;

        var query = _context.Productos
            .AsNoTracking()
            .Include(p => p.Categoria)
            .Include(p => p.Proveedor)
            .Where(p => p.Activo && (string.IsNullOrEmpty(buscar) || p.Nombre.Contains(buscar) || p.Codigo.Contains(buscar)))
            .OrderBy(p => p.Nombre);

        var total = await query.CountAsync();
        var items = await query
            .Skip((pagina - 1) * tamanoPagina)
            .Take(tamanoPagina)
            .ToListAsync();

        var vm = new PaginadoViewModel<Producto>
        {
            Items = items,
            PaginaActual = pagina,
            TamanoPagina = tamanoPagina,
            TotalRegistros = total,
            TotalPaginas = (int)Math.Ceiling((double)total / tamanoPagina),
            Buscar = buscar
        };

        return View(vm);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var producto = await _context.Productos
            .AsNoTracking()
            .Include(p => p.Categoria)
            .Include(p => p.Proveedor)
            .FirstOrDefaultAsync(p => p.Id == id && p.Activo);

        if (producto == null) return NotFound();
        return View(producto);
    }

    public IActionResult Create()
    {
        ViewData["CategoriaId"] = new SelectList(_context.Categorias.Where(c => c.Activo).OrderBy(c => c.Nombre), "Id", "Nombre");
        ViewData["ProveedorId"] = new SelectList(_context.Proveedores.Where(p => p.Activo).OrderBy(p => p.Nombre), "Id", "Nombre");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Nombre,Codigo,Descripcion,PrecioVenta,PrecioCompra,Stock,StockMinimo,CategoriaId,ProveedorId")] Producto producto)
    {
        if (ModelState.IsValid)
        {
            producto.FechaCreacion = DateTime.UtcNow;
            producto.FechaActualizacion = DateTime.UtcNow;
            producto.Activo = true;
            _context.Add(producto);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewData["CategoriaId"] = new SelectList(_context.Categorias.Where(c => c.Activo).OrderBy(c => c.Nombre), "Id", "Nombre", producto.CategoriaId);
        ViewData["ProveedorId"] = new SelectList(_context.Proveedores.Where(p => p.Activo).OrderBy(p => p.Nombre), "Id", "Nombre", producto.ProveedorId);
        return View(producto);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var producto = await _context.Productos.FindAsync(id);
        if (producto == null || !producto.Activo) return NotFound();

        ViewData["CategoriaId"] = new SelectList(_context.Categorias.Where(c => c.Activo).OrderBy(c => c.Nombre), "Id", "Nombre", producto.CategoriaId);
        ViewData["ProveedorId"] = new SelectList(_context.Proveedores.Where(p => p.Activo).OrderBy(p => p.Nombre), "Id", "Nombre", producto.ProveedorId);
        return View(producto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,Codigo,Descripcion,PrecioVenta,PrecioCompra,Stock,StockMinimo,CategoriaId,ProveedorId")] Producto producto)
    {
        if (id != producto.Id) return NotFound();

        if (ModelState.IsValid)
        {
            var original = await _context.Productos.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
            if (original == null) return NotFound();

            producto.FechaCreacion = original.FechaCreacion;
            producto.FechaActualizacion = DateTime.UtcNow;
            producto.Activo = true;
            _context.Update(producto);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewData["CategoriaId"] = new SelectList(_context.Categorias.Where(c => c.Activo).OrderBy(c => c.Nombre), "Id", "Nombre", producto.CategoriaId);
        ViewData["ProveedorId"] = new SelectList(_context.Proveedores.Where(p => p.Activo).OrderBy(p => p.Nombre), "Id", "Nombre", producto.ProveedorId);
        return View(producto);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var producto = await _context.Productos
            .AsNoTracking()
            .Include(p => p.Categoria)
            .Include(p => p.Proveedor)
            .FirstOrDefaultAsync(p => p.Id == id && p.Activo);

        if (producto == null) return NotFound();
        return View(producto);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var producto = await _context.Productos.FindAsync(id);
        if (producto != null)
        {
            producto.Activo = false;
            producto.FechaEliminacion = DateTime.UtcNow;
            producto.FechaActualizacion = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}

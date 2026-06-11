using Microsoft.EntityFrameworkCore;
using Pedidos.Data;
using Pedidos.Models;

namespace Pedidos.Repository
{
    public class ProductoRepository : IProductoRepository
    {
        private readonly DataContext _context;

        public ProductoRepository(DataContext context)
        {
            _context = context;
        }

        public void AddProductoAsync(Producto producto)
        {
            _context.Productos.Add(producto);
            _context.SaveChanges();
        }

        public void DeleteProductoAsync(int id)
        {
            _context.Productos.Where(p=>p.Id==id).ExecuteDelete();
            _context.SaveChanges();
        }

        public IEnumerable<Producto> GetProductoAsync()
        {
            return _context.Productos.ToList();
        }

        public Producto? GetProductoByIdAsync(int id)
        {
            return _context.Productos.Find(id); 
        }

        public void UpdateProductoAsync(Producto producto)
        {
            _context.Productos.Where(p => p.Id == producto.Id)
                .ExecuteUpdate(p => p
                .SetProperty(c => c.Nombre, producto.Nombre)
                .SetProperty(c => c.StockNo, producto.StockNo)
                .SetProperty(c => c.Precio, producto.Precio));
            _context.SaveChanges();

        }
    }
}

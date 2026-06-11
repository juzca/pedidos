using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pedidos.Data;
using Pedidos.Models;

namespace Pedidos.Repository
{
    public class ProductoPedidoRepository : IProductoPedidoRepository
    {
        private readonly DataContext _context;
        public ProductoPedidoRepository(DataContext context)
        {
            _context = context;
        }
        public void AddPedidoProducto(PedidoProducto pedidoProducto)
        {
            _context.PedidoProductos.Add(pedidoProducto);
            _context.SaveChanges();
        }

        public void DeletePedidoProducto(int pedidoProducto)
        {
            _context.PedidoProductos.Where(p => p.Id == pedidoProducto).ExecuteDelete();
            _context.SaveChanges();
        }

        public PedidoProducto? GetPedidoProducto(int id)
        {
            return _context.PedidoProductos.Include(p => p.Pedido).Include(p => p.Producto)
                .FirstOrDefault(p => p.Id == id);
        }
    }
}

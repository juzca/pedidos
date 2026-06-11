using Microsoft.EntityFrameworkCore;
using Pedidos.Data;
using Pedidos.Models;

namespace Pedidos.Repository
{
    public class PedidoRepository : IPedidoRepository
    {
        private readonly DataContext _context;
        public PedidoRepository(DataContext context)
        {
            _context = context;
        }
        public void AddPedidoAsync(Pedido pedido)
        {
            _context.Add(pedido);
            _context.SaveChanges();

        }

        public void AddPedidoCompleto(Pedido pedido, List<PedidoProducto> detalles)
        {
            using (var trx = _context.Database.BeginTransaction()) 
            {
                try
                {
                    // 1. Limpieza de seguridad
                    pedido.Cliente = null;

                    // 2. IMPORTANTE: Inicializamos la lista del objeto pedido
                    pedido.PedidoProductos = new List<PedidoProducto>();

                    // 3. Agregamos al objeto pedido ANTES del SaveChanges
                    foreach (var detalle in detalles)
                    {
                        // Aquí el Console.WriteLine que pusiste confirma que los datos existen
                        Console.WriteLine($"Agregando al Pedido: Prod {detalle.ProductoId}, Cant {detalle.Cantidad}");

                        pedido.PedidoProductos.Add(new PedidoProducto
                        {
                            ProductoId = detalle.ProductoId,
                            Cantidad = detalle.Cantidad,
                            Producto = null,
                            Pedido = null
                        });
                    }
                    _context.Pedidos.Add(pedido);
                    _context.SaveChanges();

                    trx.Commit();
                }
                catch (Exception ex) 
                {
                    trx.Rollback();

                    string inner = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                    throw new Exception("Error en DB: " + inner);
                }
            }
        }


        public void DeletePedidoeAsync(int id)
        {
            _context.Pedidos.Where(p => p.Id == id).ExecuteDelete();
            _context.SaveChanges();
        }

        public Pedido? GetPedidoByIdAsync(int id)
        {
            return _context.Pedidos.Include(p => p.Cliente).Include(p=>p.PedidoProductos).FirstOrDefault(p => p.Id == id);

        }

        public IEnumerable<Pedido> GetPedidosAsync()
        {
            return _context.Pedidos.Include(p => p.Cliente).ToList();
        }

        public void UpdatePedidoAsync(Pedido pedido)
        {
            _context.Pedidos.Where(p => p.Id == pedido.Id)
                .ExecuteUpdate(p => p
                    .SetProperty(p => p.FechaPedido, pedido.FechaPedido)
                    .SetProperty(p => p.Total, pedido.Total)
                    .SetProperty(p => p.Estado, pedido.Estado)
                    .SetProperty(p => p.Cliente, pedido.Cliente)
                    .SetProperty(p => p.ClienteId, pedido.ClienteId));
            _context.SaveChanges();
        }
    }
}

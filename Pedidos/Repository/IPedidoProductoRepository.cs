using Pedidos.Models;

namespace Pedidos.Repository
{
    public interface IProductoPedidoRepository
    {
        public PedidoProducto? GetPedidoProducto(int id);
        public void AddPedidoProducto(PedidoProducto pedidoProducto);
        public void DeletePedidoProducto(int pedidoProducto);
    }
}

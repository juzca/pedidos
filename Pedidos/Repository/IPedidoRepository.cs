using Pedidos.Models;

namespace Pedidos.Repository
{
    public interface IPedidoRepository
    {
        IEnumerable<Pedido> GetPedidosAsync();
        Pedido? GetPedidoByIdAsync(int id);
        void AddPedidoAsync(Pedido pedido);
        void AddPedidoCompleto(Pedido pedido, List<PedidoProducto> detalles);
        void UpdatePedidoAsync(Pedido pedido);
        void DeletePedidoeAsync(int id);
    }
}

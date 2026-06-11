using Pedidos.Models;

namespace Pedidos.DTO
{
    public class PedidoDetalle
    {
        public required Pedido Pedido { get; set; }
        public List<PedidoProducto> Detalle { get; set; }=new ();
    }
}

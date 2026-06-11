using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pedidos.Models
{
    public class Pedido
    {
        [Key]
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public Cliente? Cliente { get; set; } = null!;
        public DateTime FechaPedido { get; set; } = DateTime.Now;
        [Column(TypeName = "decimal(18,2)")]
        public decimal Total { get; set; }
        public EstadoPedido Estado { get; set; } = EstadoPedido.pendiente;
        public List<PedidoProducto>? PedidoProductos { get; set; }
    }
}

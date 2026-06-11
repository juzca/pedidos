using System.ComponentModel.DataAnnotations;

namespace Pedidos.Models
{
    public class PedidoProducto
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public int PedidoId { get; set; }
        public Pedido? Pedido { get; set; }
        [Required]
        public int ProductoId { get; set; }
        public Producto? Producto { get; set; }
        [Required]
        public int Cantidad { get; set; }  

    }
}

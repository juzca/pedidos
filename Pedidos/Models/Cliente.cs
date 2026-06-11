using System.ComponentModel.DataAnnotations;

namespace Pedidos.Models
{
    public class Cliente
    {
        [Key]
        public int Id { get; set; }
        public required string Nombre { get; set; }
        public required string Apellido { get; set; }
        [Required]
        [StringLength(60, ErrorMessage = "El mail no puede ser mayor que 60 caracteres")]
        [EmailAddress(ErrorMessage = "Formato de correo inválido.")]
        public required string Email { get; set; }
        public string Telefono { get; set; } = string.Empty;
        public DateTime Fecha { get; set; } = DateTime.Now;
        public List<Pedido> Pedidos { get; set; } = new List<Pedido>();

    }
}

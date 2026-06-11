using System.ComponentModel.DataAnnotations;

namespace Pedidos.Models
{
    public class Usuario
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [StringLength(60, ErrorMessage = "El mail no puede ser mayor que 60 caracteres")]
        [EmailAddress(ErrorMessage = "Formato de correo inválido.")]
        public required string Email { get; set; }
        [Required]
        public required string PasswordHast { get; set; }
        [Required]
        public required string Rol { get; set; }

        public int Edad { get; set; }
    }
}

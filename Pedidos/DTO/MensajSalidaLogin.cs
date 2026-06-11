namespace Pedidos.DTO
{
    public class MensajSalidaLogin
    {
        public int Codigo {  get; set; }
        public string Email { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
        public string Respuesta { get; set; } = string.Empty;
        public string Rol { get; set;} = string.Empty;
    }
}

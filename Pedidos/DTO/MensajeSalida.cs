namespace Pedidos.DTO
{
    public class MensajeSalida
    {
        public int Codigo { get; set; }
        public string Respuesta { get; set; } = string.Empty;
        public string Error { get; set;} = string.Empty;
    }
}

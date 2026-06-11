using Pedidos.DTO;
using Pedidos.Models;
using Pedidos.Repository;

namespace Pedidos.Services
{
    public class PedidoServices
    {
        private readonly IPedidoRepository _pedidoRepository;
        public PedidoServices(IPedidoRepository pedidoRepository)
        {
            _pedidoRepository = pedidoRepository;
        }
        public IEnumerable<Pedido> GetPedidosAsync()
        {
            return _pedidoRepository.GetPedidosAsync();
        }
        public Pedido? GetPedidoByIdAsync(int id)
        {
            return _pedidoRepository.GetPedidoByIdAsync(id);
        }
        public MensajeSalida AddPedidoAsync(Pedido pedido)
        {
            try
            {
                if (pedido == null)
                {
                    return new MensajeSalida { Codigo = -1, Error = "Pedido no puede ser nulo", Respuesta = "Error al agregar pedido" };
                }
                else
                {
                    Cliente cliente = new Cliente { Id = pedido.ClienteId,Nombre=string.Empty,Apellido=string.Empty,Email=string.Empty };
                    pedido.Cliente = null;
                    _pedidoRepository.AddPedidoAsync(pedido);
                    return new MensajeSalida { Codigo = 0, Respuesta = "Pedido agregado exitosamente" };
                }
                
            }
            catch (Exception ex)
            {
                return new MensajeSalida { Codigo = -1, Error = $"Error al agregar pedido: {ex.Message}", Respuesta = "Error al agregar pedido" };
            }
        }
        public MensajeSalida AddPedidoCompleto(Pedido pedido, List<PedidoProducto> detalles)
        {
            if (pedido == null)
            {
                return new MensajeSalida { Codigo = -1, Error = "Pedido no puede ser nulo", Respuesta = "Error al agregar pedido" };
            }
            else
            {
                Cliente cliente = new Cliente { Id = pedido.ClienteId, Nombre = string.Empty, Apellido = string.Empty, Email = string.Empty };
                pedido.Cliente = null;
                _pedidoRepository.AddPedidoCompleto(pedido,detalles);
                return new MensajeSalida { Codigo = 0, Respuesta = "Pedido agregado exitosamente" };
            }
        }
        public MensajeSalida UpdatePedidoAsync(Pedido pedido)
        {
            try
            {
                _pedidoRepository.UpdatePedidoAsync(pedido);
                return new MensajeSalida { Codigo = 0, Respuesta = "Pedido actualizado exitosamente" };
            }
            catch (Exception ex)
            {
                return new MensajeSalida { Codigo = -1, Error = $"Error al actualizar pedido: {ex.Message}", Respuesta = "Error al actualizar pedido" };
            }
        }
        public MensajeSalida DeletePedidoAsync(int id)
        {
            try
            {
                _pedidoRepository.DeletePedidoeAsync(id);
                return new MensajeSalida { Codigo = 0, Respuesta = "Pedido eliminado exitosamente" };
            }
            catch (Exception ex)
            {
                return new MensajeSalida { Codigo = -1, Error = $"Error al eliminar pedido: {ex.Message}", Respuesta = "Error al eliminar pedido" };
            }
        }
        public EstadoPedido GetEstadoPedido(int pedidoId)
        {
            var pedido = _pedidoRepository.GetPedidoByIdAsync(pedidoId);
            if (pedido != null)
            {
                return pedido.Estado;
            }
            throw new Exception("Pedido no encontrado");
        }
        public IEnumerable<Pedido> GetPedidosXCliente(int idCliente)
        {
            var pedidos =  _pedidoRepository.GetPedidosAsync();
            if (pedidos != null)
            {
                var pedidosCliente = pedidos.Where(p => p.ClienteId == idCliente);
                if (pedidosCliente.Any())
                {
                    return pedidosCliente;
                }
                return Enumerable.Empty<Pedido>();
            }
            else return Enumerable.Empty<Pedido>();
        }
    }
}

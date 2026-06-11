using Pedidos.DTO;
using Pedidos.Models;
using Pedidos.Repository;

namespace Pedidos.Services
{
    public class ProductoPedidoServices
    {
        IProductoPedidoRepository _productoPedidoRepository;
        public ProductoPedidoServices(IProductoPedidoRepository productoPedidoRepository)
        {
            _productoPedidoRepository = productoPedidoRepository;
        }

        public PedidoProducto? GetPedidoProducto(int id)
        {
            return _productoPedidoRepository.GetPedidoProducto(id);
        }
        public MensajeSalida AddPedidoProducto(PedidoProducto pedidoProducto) 
        { 
            MensajeSalida salida = new MensajeSalida();
            try
            {
                _productoPedidoRepository.AddPedidoProducto(pedidoProducto);
                salida.Codigo = 0;
                salida.Respuesta="Pedido Insertado correctamente";
                salida.Error = string.Empty;

            }
            catch (Exception ex)
            {
                salida.Codigo  = -1;
                salida.Respuesta = "Error al insertar Pedido correctamente";
                salida.Error = ex.Message;
            }
            return salida;
        }
        public MensajeSalida DeletePedidoProducto(int pedidoProducto) 
        {
            MensajeSalida salida = new MensajeSalida();
            try
            {
                _productoPedidoRepository.DeletePedidoProducto(pedidoProducto);
                salida.Codigo = 0;
                salida.Respuesta = "Pedido eliminado correctamente";
                salida.Error = string.Empty;
            }
            catch (Exception ex)
            {
                salida.Codigo = -1;
                salida.Respuesta = "Error al eliminar Pedido correctamente";
                salida.Error = ex.Message;
            }
            return salida;
        }
    }
}

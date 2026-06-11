using Microsoft.AspNetCore.Mvc;
using Pedidos.DTO;
using Pedidos.Models;
using Pedidos.Services;

namespace Pedidos.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PedidoController : ControllerBase
    {
        private readonly PedidoServices _pedidoServices;
        public PedidoController(PedidoServices pedidoServices)
        {
            _pedidoServices = pedidoServices;
        }
        [HttpGet("pedidosXcliente/{clienteId}")]
        
        public IActionResult getPedidos(int clienteId)
        {
            var pedidos = _pedidoServices.GetPedidosXCliente(clienteId);
            return Ok(pedidos);
        }

        [HttpGet("pedido/{idPedido}")]
        public IActionResult getPedido(int idPedido)
        {
            var pedido = _pedidoServices.GetPedidoByIdAsync(idPedido);
            return Ok(pedido);
        }
        [HttpPost]
        public IActionResult AddPedido(Pedido pedido)
        {
            var mensaje = _pedidoServices.AddPedidoAsync(pedido);
            return Ok(mensaje);
        }
        [HttpPost("AddPedidoCompleto")]
        public IActionResult AddPedidoCompleto([FromBody] PedidoDetalle pedidodetalle) 
        {
            Pedido pedido = pedidodetalle.Pedido;
            
            List<PedidoProducto> detalles = pedidodetalle.Detalle;
            var mensaje = _pedidoServices.AddPedidoCompleto(pedido, detalles);
            return Ok(mensaje);
        }

        [HttpPut]
        public IActionResult UpdatePedido(Pedido pedido)
        {
            var mensaje = _pedidoServices.UpdatePedidoAsync(pedido);
            return Ok(mensaje);
        }
        [HttpDelete]
        public IActionResult DeletePedido(int id)
        {
            var mensaje = _pedidoServices.DeletePedidoAsync(id);
            return Ok(mensaje);
        }
    }
}

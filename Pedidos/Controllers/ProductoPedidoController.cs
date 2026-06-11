using Microsoft.AspNetCore.Mvc;
using Pedidos.Models;
using Pedidos.Services;

namespace Pedidos.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductoPedidoController : ControllerBase
    {
        private readonly ProductoPedidoServices _services;
        public ProductoPedidoController(ProductoPedidoServices services)
        {
            _services = services;
        }
        [HttpGet("{id}")]
        public IActionResult GetPedidoProducto(int id)
        {

            var pedidoProducto = _services.GetPedidoProducto(id);
            return Ok(pedidoProducto);
        }
        [HttpPost]
        public IActionResult AddPedidoProducto(PedidoProducto pedidoProducto)
        {
            var producto =_services.AddPedidoProducto(pedidoProducto);
            return Ok(producto);
        }
        [HttpDelete]
        public IActionResult DeletePedido(int id)
        {
            var prod = _services.DeletePedidoProducto(id);
            return Ok(prod);
        }

    }
}

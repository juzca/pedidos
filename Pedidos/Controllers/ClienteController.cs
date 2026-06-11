using Microsoft.AspNetCore.Mvc;
using Pedidos.Models;
using Pedidos.Services;

namespace Pedidos.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClienteController : ControllerBase
    {
        private readonly ClienteService _clienteService;
        public ClienteController(ClienteService clienteService)
        {
            _clienteService = clienteService;
        }
        [HttpGet]
        public IActionResult GetClientes()
        {
            var clientes = _clienteService.GetClientesAsync();
            return Ok(clientes);
        }
        [HttpGet]
        [Route("{id}")]
        public IActionResult GetClienteById(int id)
        {
            var cliente = _clienteService.GetClienteByIdAsync(id);
            if (cliente == null)
            {
                return NotFound();
            }
            return Ok(cliente);
        }
        [HttpPost]
        public IActionResult AddCliente(Cliente cliente)
        {
            var mensaje = _clienteService.AddClienteAsync(cliente);
            return Ok(mensaje);
        }
        [HttpPut]
        public IActionResult UpdateCliente(Cliente cliente)
        {
            var mensaje = _clienteService.UpdateClienteAsync(cliente);
            return Ok(mensaje);
        }
        [HttpDelete]
        public IActionResult DeleteCliente(int id)
        {
            var mensaje = _clienteService.DeleteClienteAsync(id);
            return Ok(mensaje);
        }
    }
}

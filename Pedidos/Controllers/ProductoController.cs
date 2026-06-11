using Microsoft.AspNetCore.Mvc;
using Pedidos.Models;
using Pedidos.Services;

namespace Pedidos.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductoController : ControllerBase
    {
        ProductoServices _productoService;
        public ProductoController(ProductoServices productoService)
        {
            _productoService = productoService;
        }
        [HttpGet]
        public List<Producto> GetProductoAsync()
        {
            return _productoService.GetProductoAsync();
        }
        [HttpGet("{id}")]
        public Producto? GetProductoByIdAsync(int id)
        {
            return _productoService.GetProductoByIdAsync(id);
        }
        [HttpPost]
        public IActionResult AddProductoAsync(Producto producto)
        {
            var prod = _productoService.AddProductoAsync(producto);    
            return Ok(prod);
        }
        [HttpPut]
        public IActionResult UpdateProductoAsync(Producto producto)
        {
            var prod = _productoService.UpdateProductoAsync(producto);
            return Ok(prod);
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteProductoAsync(int id)
        {
            var prod = _productoService.DeleteProductoAsync(id);
            return Ok(prod);
        }
    }
}

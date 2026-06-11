using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pedidos.DTO;
using Pedidos.Models;
using Pedidos.Services;

namespace Pedidos.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuarioController : ControllerBase
    {
        private readonly UsuarioServices _usuarioServices;
        public UsuarioController(UsuarioServices usuarioServices)
        {
            _usuarioServices = usuarioServices;
        }
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {

            var usuario = new Usuario { Email = request.Email, PasswordHast = request.PasswordHast, Rol = string.Empty };
            var mensajeSalida = _usuarioServices.Login(usuario);
            return Ok(mensajeSalida);
        }
        [HttpPost("register")]
        public async Task<IActionResult> Register(Usuario usuario)
        {
            var mensajeSalida = _usuarioServices.AddUsuario(usuario);
            return Ok(mensajeSalida);
        }

        [HttpGet]
        public async Task<IActionResult> GetUsuarios()
        {
            var usuarios =  _usuarioServices.GetUsuariosAsync();
            return Ok(usuarios);

        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetUsuarioById(int id)
        {
            var usuario = _usuarioServices.GetUsuarioByIdAsync(id);
            if (usuario == null)
            {
                return NotFound();
            }
            return Ok(usuario);
        }
        [HttpPut]
        //[Authorize]
        public IActionResult UpdateUsuario(Usuario usuario)
        {
            var mensaje = _usuarioServices.UpdateUsuario(usuario);
            return Ok(mensaje);
        }
        [HttpDelete]
        [Authorize]
        public IActionResult DeleteUsuario(int id)
        {
            var mensaje = _usuarioServices.DeleteUsuario(id);
            return Ok(mensaje);
        }
    }
}

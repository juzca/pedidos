using Microsoft.IdentityModel.Tokens;
using Pedidos.DTO;
using Pedidos.Models;
using Pedidos.Repository;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Pedidos.Services
{
    public class UsuarioServices
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private IConfiguration _config;
        public UsuarioServices(IUsuarioRepository usuarioRepository, IConfiguration config)
        {
            _usuarioRepository = usuarioRepository;
            _config = config;
        }
        public MensajeSalida  AddUsuario(Usuario usuario)
        {
            MensajeSalida mensaje = new MensajeSalida();
            try
            {
                _usuarioRepository.AddUsuarioAsync(usuario);
                mensaje.Codigo = 0;
                mensaje.Respuesta = "Usuario agregado exitosamente";

            }
            catch (Exception ex)
            {
                mensaje.Codigo = 0;
                mensaje.Respuesta = "Error al agregar el usuario";
                mensaje.Error = ex.Message;
            }
            return mensaje;
        }
        public MensajeSalida UpdateUsuario(Usuario usuario)
        {
            MensajeSalida mensaje = new MensajeSalida();
            try
            {
                _usuarioRepository.UpdateUsuarioAsync(usuario);
                mensaje.Codigo = 0;
                mensaje.Respuesta = "Usuario actualizado exitosamente";
            }
            catch (Exception ex)
            {
                mensaje.Codigo = -1;
                mensaje.Respuesta = "Error al actualizar Usuario";
                mensaje.Error = ex.Message;
            }
            return mensaje;

        }
        public MensajeSalida DeleteUsuario(int id)
        {
            MensajeSalida mensaje = new MensajeSalida();
            try {  
                _usuarioRepository.DeleteUsuarioAsync(id);
                mensaje.Codigo = 0;
                mensaje.Respuesta = "Usuario eliminado exitosamente";
            }
            catch (Exception ex)
            {
                mensaje.Codigo = -1;
                mensaje.Respuesta = "Error al eliminar el Usuario";
                mensaje.Error = ex.Message;
            }
            return mensaje;
        }
        public Usuario? GetUsuarioByIdAsync(int id)
        {
            return _usuarioRepository.GetUsuarioByIdAsync(id);
        }
        public IEnumerable<Usuario> GetUsuariosAsync()
        {
            return _usuarioRepository.GetUsuariosAsync();
        }
        public string GenerarToken(Usuario usuario)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                new Claim(ClaimTypes.Email, usuario.Email),
                new Claim(ClaimTypes.Role, usuario.Rol?? "User")
            };
            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                expires: DateTime.Now.AddHours(1),
                signingCredentials: creds,
                claims: claims);
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
        private Usuario? ValidarUsuario(Usuario usuario)
        {
            var usuarios = _usuarioRepository.GetUsuariosAsync();
            var usuarioEncontrado = usuarios.FirstOrDefault(u => u.Email == usuario.Email && u.PasswordHast == usuario.PasswordHast);
            return usuarioEncontrado;
        }
        public MensajSalidaLogin Login(Usuario usuario)
        {
            MensajSalidaLogin login = new MensajSalidaLogin();
            Usuario? usuarioEncontrado = ValidarUsuario(usuario);
            if (usuarioEncontrado!=null)
            {
                login.Email= usuario.Email;
                login.Codigo = 0;
                login.Token= GenerarToken(usuario);
                login.Respuesta = "Login exitoso";
                login.Rol = usuarioEncontrado.Rol;

            }
            else
            {
                login.Email = string.Empty;
                login.Codigo = -1;
                login.Token = string.Empty;
                login.Respuesta = "Credenciales incorrectas";
            }
            return login;
        }
    }
}

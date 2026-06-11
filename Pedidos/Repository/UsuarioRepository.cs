using Microsoft.EntityFrameworkCore;
using Pedidos.Data;
using Pedidos.Models;

namespace Pedidos.Repository
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly DataContext _context;
        public UsuarioRepository(DataContext context)
        {
            _context = context;
        }

        public  void AddUsuarioAsync(Usuario usuario)
        {
            _context.Usuarios.Add(usuario);
            _context.SaveChanges();
        }

        public void DeleteUsuarioAsync(int id)
        {
            _context.Usuarios.Where(u => u.Id == id).ExecuteDeleteAsync();
            _context.SaveChanges();
        }

        public Usuario? GetUsuarioByIdAsync(int id)
        {
            return _context.Usuarios.Find(id);
        }

        public  IEnumerable<Usuario> GetUsuariosAsync()
        {
            return _context.Usuarios.ToList();
        }

        public void UpdateUsuarioAsync(Usuario usuario)
        {
             _context.Usuarios.Where(u => u.Id == usuario.Id)
                .ExecuteUpdate(u => u
                    .SetProperty(p => p.PasswordHast, usuario.PasswordHast)
                    .SetProperty(p => p.Rol, usuario.Rol)
                    .SetProperty(p => p.Email, usuario.Email)
                    .SetProperty(p=>p.Edad,usuario.Edad)
                    );
            _context.SaveChanges();
        }
    }
}

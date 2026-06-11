using Pedidos.Models;

namespace Pedidos.Repository
{
    public interface IUsuarioRepository
    {
        IEnumerable<Usuario> GetUsuariosAsync();
        Usuario? GetUsuarioByIdAsync(int id);
        void AddUsuarioAsync(Usuario usuario);
        void UpdateUsuarioAsync(Usuario usuario);
        void DeleteUsuarioAsync(int id);
    }
}

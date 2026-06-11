using Pedidos.Models;

namespace Pedidos.Repository
{
    public interface IClienteRepository
    {
        IEnumerable<Cliente> GetClientesAsync();
        Cliente? GetClienteByIdAsync(int id);
        void AddClienteAsync(Cliente cliente);
        void UpdateClienteAsync(Cliente cliente);
        void DeleteClienteAsync(int id);
    }
}

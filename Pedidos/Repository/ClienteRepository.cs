using Microsoft.EntityFrameworkCore;
using Pedidos.Data;
using Pedidos.Models;

namespace Pedidos.Repository
{
    public class ClienteRepository : IClienteRepository
    {
        private readonly DataContext _context;
        public ClienteRepository(DataContext context)
        {
            _context = context;
        }
        public void AddClienteAsync(Cliente cliente)
        {
            _context.Clientes.Add(cliente);
             _context.SaveChanges();
        }

        public void DeleteClienteAsync(int id)
        {
             _context.Clientes.Where(c => c.Id == id).ExecuteDelete();
            _context.SaveChanges();
        }

        public  Cliente? GetClienteByIdAsync(int id)
        {
            return _context.Clientes.Find(id);
        }

        public  IEnumerable<Cliente> GetClientesAsync()
        {
            return _context.Clientes.ToList();
        }

        public void UpdateClienteAsync(Cliente cliente)
        {
            _context.Clientes.Where(c => c.Id == cliente.Id)
                .ExecuteUpdate(c => c
                    .SetProperty(p => p.Nombre, cliente.Nombre)
                    .SetProperty(p => p.Apellido, cliente.Apellido)
                    .SetProperty(p => p.Email, cliente.Email)
                    .SetProperty(p => p.Telefono, cliente.Telefono)
                    .SetProperty(p => p.Fecha, cliente.Fecha));
            _context.SaveChanges();
        }
    }
}

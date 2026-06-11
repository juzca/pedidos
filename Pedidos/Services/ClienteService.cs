using Pedidos.DTO;
using Pedidos.Models;
using Pedidos.Repository;

namespace Pedidos.Services
{
    public class ClienteService
    {
        private readonly IClienteRepository _clienteRepository;
        public ClienteService(IClienteRepository clienteRepository)
        {
            _clienteRepository = clienteRepository;
        }
            public IEnumerable<Cliente> GetClientesAsync()
            {
                return _clienteRepository.GetClientesAsync();
            }
            public  Cliente? GetClienteByIdAsync(int id)
            {
                return _clienteRepository.GetClienteByIdAsync(id);
            }
            public MensajeSalida AddClienteAsync(Cliente cliente)
            {
                try
                {
                    _clienteRepository.AddClienteAsync(cliente);
                    return new MensajeSalida { Codigo = 0, Respuesta = "Cliente agregado exitosamente" };
                }
                catch (Exception ex)
                {
                    return new MensajeSalida { Codigo = -1, Error = $"Error al agregar cliente: {ex.Message}", Respuesta= "Error al agregar cliente" };
                }
            }
            public MensajeSalida UpdateClienteAsync(Cliente cliente)
            {
                try
                {
                    _clienteRepository.UpdateClienteAsync(cliente);
                    return new MensajeSalida { Codigo = 0, Respuesta = "Cliente actualizado exitosamente" };
                }
                catch (Exception ex)
                {
                    return new MensajeSalida { Codigo = -1, Error = $"Error al actualizar cliente: {ex.Message}", Respuesta= "Error al actualizar cliente" };
                }
                
            }
        public MensajeSalida DeleteClienteAsync(int id)
        {
            
            try
            {
                _clienteRepository.DeleteClienteAsync(id);
                return new MensajeSalida { Codigo = 0, Respuesta = "Cliente eliminado exitosamente" };
            }
            catch (Exception ex)
            {
                return new MensajeSalida { Codigo = -1, Error = $"Error al eliminar cliente: {ex.Message}", Respuesta= "Error al eliminar cliente" };
            }
        }
    }
}

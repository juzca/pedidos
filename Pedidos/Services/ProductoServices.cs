using Pedidos.DTO;
using Pedidos.Models;
using Pedidos.Repository;

namespace Pedidos.Services
{
    public class ProductoServices
    {
        IProductoRepository _repository;
        public ProductoServices(IProductoRepository repository)
        {
            this._repository = repository;
        }
        public List<Producto> GetProductoAsync()
        {
            var productos = _repository.GetProductoAsync();
            if (productos != null)
            {
                return productos.ToList();
            }
            return new List<Producto>();

        }
        public Producto? GetProductoByIdAsync(int id)
        {
            return _repository.GetProductoByIdAsync(id);
        }
        public MensajeSalida AddProductoAsync(Producto producto)
        {
            MensajeSalida salida = new MensajeSalida();
            try
            {
                _repository.AddProductoAsync(producto);
                salida.Codigo = 0;
                salida.Respuesta = "Producto agregado correctamente";
                salida.Error = string.Empty;
            }
            catch (Exception ex)
            {
                salida.Codigo = -1;
                salida.Respuesta = "Error al agregar el producto";
                salida.Error = ex.Message;
                
            }
            return salida;
        }
        public MensajeSalida UpdateProductoAsync(Producto producto)
        {
            MensajeSalida salida = new MensajeSalida();
            try
            {
                _repository.UpdateProductoAsync(producto);
                salida.Codigo = 0;
                salida.Respuesta = "Producto actualizado correctamente";
                salida.Error = string.Empty;
            }
            catch (Exception ex)
            {
                salida.Codigo = -1;
                salida.Respuesta = "Error al actualizar el producto";
                salida.Error = ex.Message;
            }
            return salida;
        }
        public MensajeSalida DeleteProductoAsync(int id)
        {
            MensajeSalida salida = new MensajeSalida();
            try
            {
                _repository.DeleteProductoAsync(id);
                salida.Codigo = 0;
                salida.Respuesta = "Producto eliminado correctamente";
                salida.Error = string.Empty;
            }
            catch (Exception ex)
            {
                salida.Codigo = -1;
                salida.Respuesta = "Error al eliminar el producto";
                salida.Error = ex.Message;
            }
            return salida;
        }
    }
}

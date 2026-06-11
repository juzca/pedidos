using Pedidos.Models;

namespace Pedidos.Repository
{
    public interface IProductoRepository
    {
        IEnumerable<Producto> GetProductoAsync();
        Producto? GetProductoByIdAsync(int id);
        void AddProductoAsync(Producto producto);
        void UpdateProductoAsync(Producto producto);
        void DeleteProductoAsync(int id);
    }
}

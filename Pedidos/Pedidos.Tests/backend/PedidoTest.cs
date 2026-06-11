using Moq;
using NUnit.Framework;
using Pedidos.Models;
using Pedidos.Repository;

namespace Sistema_Pedidos.Tests.backend
{
    internal class PedidoTest
    {
        [Test]
        public async Task GetPedidosAsyncTest()
        {
            // 1. Arrange (Preparar)
            // Usamos Moq para simular la interfaz que definiste
            var mockRepo = new Mock<IPedidoRepository>();
            var pedidosFalsos = new List<Pedido>
            {
                new Pedido { Id = 1, ClienteId = 1, FechaPedido = DateTime.Now, Total = 100 },
                new Pedido { Id = 2, ClienteId = 2, FechaPedido = DateTime.Now, Total = 200 }
            };
            mockRepo.Setup(repo => repo.GetPedidosAsync())
                    .Returns(pedidosFalsos);
            // 2. Act (Actuar)
            var resultado = mockRepo.Object.GetPedidosAsync();
            // 3. Assert (Afirmar)
            Assert.NotNull(resultado);
            Assert.AreEqual(2, resultado.Count());
            Assert.True(resultado.Any(p => p.ClienteId == 1));
        }
        [Test]
        public async Task GetPedidoTest()
        {
            // 1. Arrange (Preparar)
            // Usamos Moq para simular la interfaz que definiste
            var mockRepo = new Mock<IPedidoRepository>();
            var pedidoFalso = new Pedido
            {
                Id = 1,
                ClienteId = 1,
                FechaPedido = DateTime.Now,
                Total = 100
            };
            mockRepo.Setup(repo => repo.GetPedidoByIdAsync(1)).Returns(pedidoFalso);
            // 2. Act (Actuar)
            var resultado = mockRepo.Object.GetPedidoByIdAsync(1);
            // 3. Assert (Afirmar)
            Assert.NotNull(resultado);

            Assert.AreEqual(1, resultado != null ? resultado.Id : 0);
            Assert.True((resultado != null ? resultado.Id : 0) == 1);
        }
        [Test]
        public async Task GetPedidoTestAsync()
        {
            // 1. Arrange (Preparar)
            var mockRepo = new Mock<IPedidoRepository>();
            var nuevoPedido = new Pedido
            {
                Id = 3,
                ClienteId = 1,
                FechaPedido = DateTime.Now,
                Total = 150
            };
            mockRepo.Setup(repo => repo.AddPedidoAsync(nuevoPedido));
            // 2. Act (Actuar)
            mockRepo.Object.AddPedidoAsync(nuevoPedido);
            // 3. Assert (Afirmar)
            mockRepo.Verify(repo => repo.AddPedidoAsync(nuevoPedido), Times.Once);
        }
        [Test]
        public async Task DeletePedidoTestAsync()
        {
            // 1. Arrange (Preparar)
            var mockRepo = new Mock<IPedidoRepository>();
            int pedidoId = 1;
            mockRepo.Setup(repo => repo.DeletePedidoeAsync(pedidoId));
            // 2. Act (Actuar)
            mockRepo.Object.DeletePedidoeAsync(pedidoId);
            // 3. Assert (Afirmar)
            mockRepo.Verify(repo => repo.DeletePedidoeAsync(pedidoId), Times.Once);
        }
        [Test]
        public async Task UpdatePedidoTestAsync()
        {
            // 1. Arrange (Preparar)
            var mockRepo = new Mock<IPedidoRepository>();
            var pedidoActualizado = new Pedido
            {
                Id = 1,
                ClienteId = 1,
                FechaPedido = DateTime.Now,
                Total = 120
            };
            mockRepo.Setup(repo => repo.UpdatePedidoAsync(pedidoActualizado));
            // 2. Act (Actuar)
            mockRepo.Object.UpdatePedidoAsync(pedidoActualizado);
            // 3. Assert (Afirmar)
            mockRepo.Verify(repo => repo.UpdatePedidoAsync(pedidoActualizado), Times.Once);
        }
    }
}

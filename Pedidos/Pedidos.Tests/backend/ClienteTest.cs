using Moq;
using NUnit.Framework;
using Pedidos.Models;
using Pedidos.Repository;

namespace Pedidos.Tests.backend
{
    internal class ClienteTest
    {
        [Test]
        public async Task GetClientesAsyncTest()
        {
            // 1. Arrange (Preparar)
            // Usamos Moq para simular la interfaz que definiste
            var mockRepo = new Mock<IClienteRepository>();
            var clientesFalsos = new List<Cliente>
            {
                new Cliente { Id = 1, Nombre = "Juan", Apellido = "Perez", Email = "juan@test.com" },
                new Cliente { Id = 2, Nombre = "Maria", Apellido = "Lopez", Email = "maria@test.com" }
            };

            mockRepo.Setup(repo => repo.GetClientesAsync())
                    .Returns(clientesFalsos);

            // 2. Act (Actuar)
            var resultado =  mockRepo.Object.GetClientesAsync();

            // 3. Assert (Afirmar)
            Assert.NotNull(resultado);
            Assert.AreEqual(2, resultado.Count());
            Assert.True(resultado.Any(c => c.Nombre == "Juan"));
        }
        [Test]
        public async Task GetClienteTest()
        {
            // 1. Arrange (Preparar)
            // Usamos Moq para simular la interfaz que definiste
            var mockRepo = new Mock<IClienteRepository>();
            var clienteFalso = new Cliente
            {
                Id = 1,
                Nombre = "Juan",
                Apellido = "Perez",
                Email = "juan@test.com"
            };

            mockRepo.Setup(repo => repo.GetClienteByIdAsync(1))
                    .Returns(clienteFalso);

            // 2. Act (Actuar)
            var resultado = mockRepo.Object.GetClienteByIdAsync(1);

            // 3. Assert (Afirmar)
            Assert.NotNull(resultado);
            Assert.AreEqual(1, resultado != null ? resultado.Id : 0);
            Assert.True((resultado != null ? resultado.Nombre : "") == "Juan");
        }
        [Test]
        public async Task AddClienteTest()
        {
            // Arrange
            var mockRepo = new Mock<IClienteRepository>();
            var nuevoCliente = new Cliente { Nombre = "Juan", Apellido = "Pihuave", Fecha = DateTime.Now, Email = "saiyan@test.com" };

            // Act
            mockRepo.Object.AddClienteAsync(nuevoCliente);

            // Assert
            // Verificamos que el repositorio realmente intentó guardar
            mockRepo.Verify(r => r.AddClienteAsync(It.IsAny<Cliente>()), Times.Once);
        }
        [Test]
        public async Task RemoveClienteTest()
        {
            // Arrange
            var mockRepo = new Mock<IClienteRepository>();
            int clienteId = 1;
            // Act
            mockRepo.Object.DeleteClienteAsync(clienteId);
            // Assert
            // Verificamos que el repositorio realmente intentó eliminar
            mockRepo.Verify(r => r.DeleteClienteAsync(clienteId), Times.Once);
        }
        [Test]
        public async Task UpdateClienteTest()
        {
            // Arrange
            var mockRepo = new Mock<IClienteRepository>();
            var nuevoCliente = new Cliente { Nombre = "Juan", Apellido = "Pihuave", Fecha = DateTime.Now, Email = "saiyan@test.com" };
            var clienteUpdate = new Cliente { Id = 1, Nombre = "Juan", Apellido = "Pihuave", Fecha = DateTime.Now, Email = "saiyan@test.com" };

            // Act
            mockRepo.Object.UpdateClienteAsync(nuevoCliente);

            // Assert
            // Verificamos que el repositorio realmente intentó guardar
            mockRepo.Verify(r => r.UpdateClienteAsync(clienteUpdate), Times.Once);
        }
    }
}

using Moq;
using NUnit.Framework;
using Pedidos.Models;
using Pedidos.Repository;

namespace Sistema_Pedidos.Tests.backend
{
    internal class UsuarioTest
    {
        [Test]
        public async Task GetUsuariosAsyncTest()
        {
            // 1. Arrange (Preparar)
            // Usamos Moq para simular la interfaz que definiste
            var mockRepo = new Mock<IUsuarioRepository>();
            var usuariosFalsos = new List<Usuario>
                {
                    new Usuario { Id = 1, Email = "admin@test.com", PasswordHast = "hashedpassword", Rol = "Admin" },
                    new Usuario { Id = 2, Email = "user@test.com", PasswordHast = "hashedpassword", Rol = "User" }
                 };
            mockRepo.Setup(repo => repo.GetUsuariosAsync())
                    .Returns(usuariosFalsos);
            var resultado = mockRepo.Object.GetUsuariosAsync();
            Assert.IsNotNull(resultado);
            Assert.AreEqual(2, resultado.Count());
            Assert.IsTrue(resultado.Any(u => u.Email == "admin@test.com"));
        }
        [Test]
        public async Task GetUsuarioTest()
        {
            // 1. Arrange (Preparar)
            // Usamos Moq para simular la interfaz que definiste
            var mockRepo = new Mock<IUsuarioRepository>();
            var usuarioFalso = new Usuario
            {
                Id = 1,
                Email = "admin@test.com",
                PasswordHast = "hashedpassword",
                Rol = "Admin"
            };
            mockRepo.Setup(repo => repo.GetUsuarioByIdAsync(1)).Returns(usuarioFalso);
            var resultado = mockRepo.Object.GetUsuarioByIdAsync(1);
            Assert.IsNotNull(resultado);
            Assert.AreEqual(1, resultado != null ? resultado.Id : 0);
            Assert.True((resultado != null ? resultado.Email : "") == "admin@test.com");
        }
        [Test]
        public async Task AddUsuarioTest()
        {
            // 1. Arrange (Preparar)
            var mockRepo = new Mock<IUsuarioRepository>();
            var nuevoUsuario = new Usuario
            {
                Id = 3,
                Email = "admin@test.com",
                PasswordHast = "hashedpassword",
                Rol = "Admin"
            };
            mockRepo.Setup(repo => repo.AddUsuarioAsync(nuevoUsuario));
        }
        [Test]
        public async Task RemoveUsuarioTest()
        {
            // 1. Arrange (Preparar)
            var mockRepo = new Mock<IUsuarioRepository>();
            int usuarioId = 1;
            mockRepo.Setup(repo => repo.DeleteUsuarioAsync(usuarioId));

        }
        [Test]
        public async Task UpdateUsuarioTest()
        {
            // 1. Arrange (Preparar)
            var mockRepo = new Mock<IUsuarioRepository>();
            var usuarioExistente = new Usuario
            {
                Id = 1,
                Email = "admin@test.com",
                PasswordHast = "hashedpassword",
                Rol = "Admin"
            };
            var usuarioActualizado = new Usuario
            {
                Id = 1,
                Email = "admin1@test.com",
                PasswordHast = "hashedpassword",
                Rol = "Admin"
            };
            mockRepo.Verify(repo => repo.UpdateUsuarioAsync(usuarioActualizado), Times.Once);
        }
    }
}

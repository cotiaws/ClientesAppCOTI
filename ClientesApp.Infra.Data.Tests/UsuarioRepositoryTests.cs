using ClientesApp.Domain.Entities;
using ClientesApp.Infra.Data.Contexts;
using ClientesApp.Infra.Data.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ClientesApp.Infra.Data.Tests
{
    public class UsuarioRepositoryTests
    {
        private DataContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<DataContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            var context = new DataContext(options);
            context.Database.EnsureCreated();
            return context;
        }

        private Cliente CriarCliente()
        {
            return new Cliente
            {
                Id = Guid.NewGuid(),
                Nome = "João da Silva",
                Email = "joao.silva@test.com",
                Cpf = "12345678901",
                Ativo = true,
                DataHoraCriacao = DateTime.Now,
                DataHoraUltimaAlteracao = DateTime.Now
            };
        }

        [Fact]
        public void Deve_Adicionar_Cliente()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var repo = new ClienteRepository(context);
            var cliente = CriarCliente();

            // Act
            repo.Add(cliente);

            // Assert
            var clienteDb = context.Set<Cliente>().FirstOrDefault(c => c.Id == cliente.Id);
            Assert.NotNull(clienteDb);
            Assert.Equal("João da Silva", clienteDb.Nome);
        }

        [Fact]
        public void Deve_Atualizar_Cliente()
        {
            var context = GetInMemoryDbContext();
            var repo = new ClienteRepository(context);
            var cliente = CriarCliente();
            repo.Add(cliente);

            cliente.Nome = "Maria Oliveira";
            repo.Update(cliente);

            var clienteDb = context.Set<Cliente>().FirstOrDefault(c => c.Id == cliente.Id);
            Assert.Equal("Maria Oliveira", clienteDb.Nome);
        }

        [Fact]
        public void Deve_Deletar_Cliente()
        {
            var context = GetInMemoryDbContext();
            var repo = new ClienteRepository(context);
            var cliente = CriarCliente();
            repo.Add(cliente);

            repo.Delete(cliente);

            var clienteDb = context.Set<Cliente>().FirstOrDefault(c => c.Id == cliente.Id);
            Assert.Null(clienteDb);
        }

        [Fact]
        public void Deve_Retornar_Cliente_Por_Id()
        {
            var context = GetInMemoryDbContext();
            var repo = new ClienteRepository(context);
            var cliente = CriarCliente();
            repo.Add(cliente);

            var clienteDb = repo.GetById(cliente.Id);

            Assert.NotNull(clienteDb);
            Assert.Equal(cliente.Email, clienteDb.Email);
        }

        [Fact]
        public void Deve_Verificar_Se_Existe_Cliente_Por_Email()
        {
            var context = GetInMemoryDbContext();
            var repo = new ClienteRepository(context);
            var cliente = CriarCliente();
            repo.Add(cliente);

            var existe = repo.Any(c => c.Email == cliente.Email);

            Assert.True(existe);
        }

        [Fact]
        public void Deve_Retornar_Lista_Com_Skip_Take()
        {
            var context = GetInMemoryDbContext();
            var repo = new ClienteRepository(context);

            for (int i = 1; i <= 10; i++)
            {
                repo.Add(new Cliente
                {
                    Id = Guid.NewGuid(),
                    Nome = $"Cliente {i}",
                    Email = $"cliente{i}@test.com",
                    Cpf = $"{i:D11}",
                    Ativo = true,
                    DataHoraCriacao = DateTime.Now,
                    DataHoraUltimaAlteracao = DateTime.Now
                });
            }

            var lista = repo.Get(2, 5, c => c.Ativo);

            Assert.Equal(5, lista.Count);
            Assert.DoesNotContain(lista, c => c.Nome == "Cliente 1");
            Assert.DoesNotContain(lista, c => c.Nome == "Cliente 2");
        }
    }
}

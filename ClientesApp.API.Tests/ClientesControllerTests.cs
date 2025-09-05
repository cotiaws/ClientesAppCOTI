using ClientesApp.Domain.Models;
using FluentAssertions;
using System.Net.Http.Json;
using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace ClientesApp.API.Tests
{
    public class ClientesControllerTests
            : IClassFixture<CustomWebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        public ClientesControllerTests(CustomWebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();
            //_client = new WebApplicationFactory<Program>().CreateClient();
        }

        [Fact]
        public async Task Post_Deve_Criar_Cliente()
        {
            var cliente = new ClienteIn
            {
                Nome = "João da Silva",
                Email = "joao.silva@test.com",
                Cpf = "12345678901"
            };

            var response = await _client.PostAsJsonAsync("/api/clientes/criar", cliente);

            response.StatusCode.Should().Be(HttpStatusCode.Created);

            var result = await response.Content.ReadFromJsonAsync<ClienteOut>();
            result.Should().NotBeNull();
            result!.Nome.Should().Be("João da Silva");
            result.Email.Should().Be("joao.silva@test.com");
        }

        [Fact]
        public async Task GetAll_Deve_Retornar_Clientes()
        {
            await _client.PostAsJsonAsync("/api/clientes/criar", new ClienteIn
            {
                Nome = "Maria Oliveira",
                Email = "maria@test.com",
                Cpf = "98765432100"
            });

            var response = await _client.GetAsync("/api/clientes/obter-todos");

            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var result = await response.Content.ReadFromJsonAsync<List<ClienteOut>>();
            result.Should().NotBeNull();
            result!.Should().Contain(c => c.Nome == "Maria Oliveira");
        }

        [Fact]
        public async Task GetById_Deve_Retornar_Cliente()
        {
            var clienteCriado = await (await _client.PostAsJsonAsync("/api/clientes/criar", new ClienteIn
            {
                Nome = "Carlos Teste",
                Email = "carlos@test.com",
                Cpf = "11122233344"
            })).Content.ReadFromJsonAsync<ClienteOut>();

            var response = await _client.GetAsync($"/api/clientes/obter-por-id/{clienteCriado!.Id}");

            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var result = await response.Content.ReadFromJsonAsync<ClienteOut>();
            result.Should().NotBeNull();
            result!.Email.Should().Be("carlos@test.com");
        }

        [Fact]
        public async Task Patch_Deve_Atualizar_Cliente()
        {
            // Arrange - cria cliente inicial
            var clienteCriado = await (await _client.PostAsJsonAsync("/api/clientes/criar", new ClienteIn
            {
                Nome = "Cliente Original",
                Email = "original@test.com",
                Cpf = "99988877766"
            })).Content.ReadFromJsonAsync<ClienteOut>();

            var clienteAtualizado = new ClienteIn
            {
                Nome = "Cliente Alterado",
                Email = "alterado@test.com",
                Cpf = "99988877766" // mesmo CPF
            };

            // Act - chama PATCH para atualizar
            var response = await _client.PatchAsJsonAsync($"/api/clientes/alterar/{clienteCriado!.Id}", clienteAtualizado);

            // Assert - verifica resposta
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var result = await response.Content.ReadFromJsonAsync<ClienteOut>();
            result.Should().NotBeNull();
            result!.Nome.Should().Be("Cliente Alterado");
            result.Email.Should().Be("alterado@test.com");

            // Garantir que o GET por ID retorna atualizado
            var getResponse = await _client.GetAsync($"/api/clientes/obter-por-id/{clienteCriado.Id}");
            var clienteDb = await getResponse.Content.ReadFromJsonAsync<ClienteOut>();
            clienteDb!.Nome.Should().Be("Cliente Alterado");
        }

        [Fact]
        public async Task Delete_Deve_Inativar_Cliente()
        {
            var clienteCriado = await (await _client.PostAsJsonAsync("/api/clientes/criar", new ClienteIn
            {
                Nome = "Pedro Excluir",
                Email = "pedro@test.com",
                Cpf = "55566677788"
            })).Content.ReadFromJsonAsync<ClienteOut>();

            var response = await _client.DeleteAsync($"/api/clientes/inativar/{clienteCriado!.Id}");

            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var result = await response.Content.ReadFromJsonAsync<ClienteOut>();
            result!.Nome.Should().Be("Pedro Excluir");
        }
    }
}

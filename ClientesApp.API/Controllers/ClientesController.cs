using ClientesApp.Domain.Models;
using ClientesApp.Domain.Ports.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ClientesApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientesController (IClienteService clienteService) : ControllerBase
    {
        [HttpPost("criar")]
        [ProducesResponseType(typeof(ClienteOut), 201)]
        public IActionResult Post([FromBody] ClienteIn cliente)
            => StatusCode(201, clienteService.CriarCliente(cliente));

        [HttpPatch("alterar/{id}")]
        [ProducesResponseType(typeof(ClienteOut), 200)]
        public IActionResult Patch(Guid id, [FromBody] ClienteIn cliente)
            => StatusCode(200, clienteService.AtualizarCliente(id, cliente));

        [HttpDelete("inativar/{id}")]
        [ProducesResponseType(typeof(ClienteOut), 200)]
        public IActionResult Delete(Guid id)
            => StatusCode(200, clienteService.InativarCliente(id));

        [HttpGet("obter-todos")]
        [ProducesResponseType(typeof(List<ClienteOut>), 200)]
        public IActionResult GetAll([FromQuery] int skip = 0, [FromQuery] int take = 25)
            => StatusCode(200, clienteService.ConsultarClientes(skip, take));

        [HttpGet("obter-por-id/{id}")]
        [ProducesResponseType(typeof(ClienteOut), 200)]
        public IActionResult GetById(Guid id)
            => StatusCode(200, clienteService.ObterClientePorId(id));

        [HttpGet("obter-por-cpf/{cpf}")]
        [ProducesResponseType(typeof(ClienteOut), 200)]
        public IActionResult GetByCpf(string cpf)
            => StatusCode(200, clienteService.ObterClientePorCpf(cpf));

        [HttpGet("obter-por-email/{email}")]
        [ProducesResponseType(typeof(ClienteOut), 200)]
        public IActionResult GetByEmail(string email)
            => StatusCode(200, clienteService.ObterClientePorEmail(email));
    }
}

using ClientesApp.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientesApp.Domain.Ports.Services
{
    /// <summary>
    /// Interface para Porta primária de serviços de cliente.
    /// </summary>
    public interface IClienteService
    {
        ClienteOut CriarCliente(ClienteIn cliente);
        ClienteOut AtualizarCliente(Guid id, ClienteIn cliente);
        ClienteOut InativarCliente(Guid id);
        List<ClienteOut> ConsultarClientes(int pagina, int tamanho);
        ClienteOut? ObterClientePorCpf(string cpf);
        ClienteOut? ObterClientePorEmail(string email);
        ClienteOut? ObterClientePorId(Guid id);
    }
}

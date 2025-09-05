using ClientesApp.Domain.Entities;
using ClientesApp.Domain.Exceptions;
using ClientesApp.Domain.Models;
using ClientesApp.Domain.Ports.Repositories;
using ClientesApp.Domain.Ports.Services;
using ClientesApp.Domain.Validators;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientesApp.Domain.Services
{
    /// <summary>
    /// Classe de serviço para a entidade Cliente.
    /// </summary>
    public class ClienteService (IClienteRepository clienteRepository) : IClienteService
    {
        public ClienteOut CriarCliente(ClienteIn cliente)
        {
            var novoCliente = new Cliente
            {
                Nome = cliente.Nome ?? string.Empty,
                Email = cliente.Email ?? string.Empty,
                Cpf = cliente.Cpf ?? string.Empty
            };

            var validator = new ClienteValidator();
            var result = validator.Validate(novoCliente);

            if (!result.IsValid)
                throw new ValidationException(result.Errors);

            if (clienteRepository.Any(c => c.Cpf.Equals(novoCliente.Cpf)))
                throw new CpfJaCadastradoException(novoCliente.Cpf);

            if (clienteRepository.Any(c => c.Email.Equals(novoCliente.Email)))
                throw new EmailJaCadastradoException(novoCliente.Email);

            clienteRepository.Add(novoCliente);

            return CopyToClienteOut(novoCliente);
        }

        public ClienteOut AtualizarCliente(Guid id, ClienteIn cliente)
        {
            var edicaoCliente = clienteRepository.GetById(id);

            if (edicaoCliente == null)
                throw new ClienteNaoEncontradoException();

            if (!string.IsNullOrEmpty(cliente.Nome)) edicaoCliente.Nome = cliente.Nome;
            if (!string.IsNullOrEmpty(cliente.Email)) edicaoCliente.Email = cliente.Email;
            if (!string.IsNullOrEmpty(cliente.Cpf)) edicaoCliente.Cpf = cliente.Cpf;

            var validator = new ClienteValidator();
            var result = validator.Validate(edicaoCliente);

            if (!result.IsValid)
                throw new ValidationException(result.Errors);

            if (clienteRepository.Any(c => c.Cpf.Equals(edicaoCliente.Cpf) && c.Id != edicaoCliente.Id))
                throw new CpfJaCadastradoException(edicaoCliente.Cpf);

            if (clienteRepository.Any(c => c.Email.Equals(edicaoCliente.Email) && c.Id != edicaoCliente.Id))
                throw new EmailJaCadastradoException(edicaoCliente.Email);

            clienteRepository.Update(edicaoCliente);

            return CopyToClienteOut(edicaoCliente);
        }

        public ClienteOut InativarCliente(Guid id)
        {
            var cliente = clienteRepository.GetById(id);

            if (cliente == null)
                throw new ClienteNaoEncontradoException();

            cliente.Ativo = false;

            clienteRepository.Update(cliente);

            return CopyToClienteOut(cliente);
        }

        public List<ClienteOut> ConsultarClientes(int pagina, int tamanho)
        {
            var clientes = clienteRepository.Get(pagina, tamanho, c => c.Ativo);

            return clientes.Select(c => CopyToClienteOut(c)).ToList();
        }

        public ClienteOut? ObterClientePorCpf(string cpf)
        {
            var cliente = clienteRepository.Get(c => c.Cpf.Equals(cpf) && c.Ativo);

            if (cliente == null)
                throw new ClienteNaoEncontradoException();

            return CopyToClienteOut(cliente);
        }

        public ClienteOut? ObterClientePorEmail(string email)
        {
            var cliente = clienteRepository.Get(c => c.Email.Equals(email) && c.Ativo);

            if (cliente == null)
                throw new ClienteNaoEncontradoException();

            return CopyToClienteOut(cliente);
        }

        public ClienteOut? ObterClientePorId(Guid id)
        {
            var cliente = clienteRepository.GetById(id);

            if (cliente == null)
                throw new ClienteNaoEncontradoException();

            return CopyToClienteOut(cliente);
        }

        private ClienteOut CopyToClienteOut(Cliente cliente)
        {
            return new ClienteOut
            {
                Id = cliente.Id,
                Nome = cliente.Nome,
                Email = cliente.Email,
                Cpf = cliente.Cpf,
                DataHoraCriacao = cliente.DataHoraCriacao,
                DataHoraUltimaAlteracao = cliente.DataHoraCriacao
            };
        }
    }
}

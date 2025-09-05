using ClientesApp.Domain.Entities;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientesApp.Domain.Validators
{
    /// <summary>
    /// Classe para validação de dados do cliente.
    /// </summary>
    public class ClienteValidator : AbstractValidator<Cliente>
    {
        public ClienteValidator()
        {
            // Nome obrigatório, mínimo de 3 e máximo de 100 caracteres
            RuleFor(c => c.Nome)
                .NotEmpty().WithMessage("O nome do cliente é obrigatório.")
                .Length(3, 100).WithMessage("O nome deve ter entre 3 e 100 caracteres.");

            // Email obrigatório e com formato válido
            RuleFor(c => c.Email)
                .NotEmpty().WithMessage("O email do cliente é obrigatório.")
                .EmailAddress().WithMessage("O email informado não é válido.")
                .MaximumLength(150).WithMessage("O email deve ter no máximo 150 caracteres.");

            // CPF obrigatório, 11 dígitos
            RuleFor(c => c.Cpf)
                .NotEmpty().WithMessage("O CPF do cliente é obrigatório.")
                .Matches(@"^\d{11}$").WithMessage("O CPF deve conter exatamente 11 dígitos numéricos.");
        }
    }
}

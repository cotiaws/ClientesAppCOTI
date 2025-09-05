using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientesApp.Domain.Exceptions
{
    /// <summary>
    /// Classe de exceção para cpf já cadastrado.
    /// </summary>
    public class CpfJaCadastradoException : Exception
    {
        private readonly string _cpf;

        public CpfJaCadastradoException(string cpf)
        {
            _cpf = cpf;
        }

        public override string Message
        {
            get 
            { 
                return $"O CPF '{_cpf}' informado já está cadastrado para outro cliente."; 
            }
        }
    }
}

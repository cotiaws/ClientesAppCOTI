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
    public class EmailJaCadastradoException : Exception
    {
        private readonly string _email;

        public EmailJaCadastradoException(string email)
        {
            _email = email;
        }

        public override string Message
        {
            get
            {
                return $"O endereço de email informado '{_email}' já está cadastrado para outro cliente.";
            }
        }
    }
}

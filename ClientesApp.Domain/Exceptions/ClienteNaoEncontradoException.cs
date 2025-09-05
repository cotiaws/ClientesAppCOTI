using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientesApp.Domain.Exceptions
{
    /// <summary>
    /// Classe de exceção para cliente não encontrado.
    /// </summary>
    public class ClienteNaoEncontradoException : Exception
    {
        public override string Message
        {
            get
            {
                return "Cliente não encontrado. Verifique os parâmetros informados.";
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientesApp.Domain.Models
{
    /// <summary>
    /// Modelo para entrada de dados de cliente
    /// </summary>
    public class ClienteIn
    {
        public string? Nome { get; set; }
        public string? Email { get; set; }
        public string? Cpf { get; set; }
    }
}

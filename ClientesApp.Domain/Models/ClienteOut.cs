using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientesApp.Domain.Models
{
    /// <summary>
    /// Modelo para saída de dados de cliente
    /// </summary>
    public class ClienteOut
    {
        public Guid Id { get; set; }
        public string? Nome { get; set; }
        public string? Email { get; set; }
        public string? Cpf { get; set; }
        public DateTime DataHoraCriacao { get; set; }
        public DateTime DataHoraUltimaAlteracao { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientesApp.Domain.Entities
{
    /// <summary>
    /// Entidade de domínio para Cliente.
    /// </summary>
    public class Cliente
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Nome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Cpf { get; set; } = string.Empty;
        public bool Ativo { get; set; } = true;
        public DateTime DataHoraCriacao { get; set; } = DateTime.Now;
        public DateTime DataHoraUltimaAlteracao { get; set; } = DateTime.Now;
    }
}

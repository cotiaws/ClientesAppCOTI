using ClientesApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientesApp.Domain.Ports.Repositories
{
    /// <summary>
    /// Interface para repositório de cliente.
    /// </summary>
    public interface IClienteRepository : IBaseRepository<Cliente, Guid>
    {

    }
}

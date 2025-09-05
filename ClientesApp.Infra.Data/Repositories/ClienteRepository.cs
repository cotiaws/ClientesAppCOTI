using ClientesApp.Domain.Entities;
using ClientesApp.Domain.Ports.Repositories;
using ClientesApp.Infra.Data.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientesApp.Infra.Data.Repositories
{
    /// <summary>
    /// Classe de repositório para cliente
    /// </summary>
    public class ClienteRepository (DataContext dataContext) 
        : BaseRepository<Cliente, Guid> (dataContext), IClienteRepository
    {
        
    }
}

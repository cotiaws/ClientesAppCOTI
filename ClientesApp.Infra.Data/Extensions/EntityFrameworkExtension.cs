using ClientesApp.Domain.Ports.Repositories;
using ClientesApp.Infra.Data.Contexts;
using ClientesApp.Infra.Data.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientesApp.Infra.Data.Extensions
{
    public static class EntityFrameworkExtension
    {
        public static IServiceCollection AddEntityFramework(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("ClientesApp");

            services.AddDbContext<DataContext>(options => options.UseSqlServer(connectionString));

            services.AddTransient<IClienteRepository, ClienteRepository>();

            return services;
        }
    }
}

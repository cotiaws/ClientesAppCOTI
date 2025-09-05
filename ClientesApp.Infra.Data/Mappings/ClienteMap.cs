using ClientesApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientesApp.Infra.Data.Mappings
{
    /// <summary>
    /// Classe para mapeamento da entidade Cliente
    /// </summary>
    public class ClienteMap : IEntityTypeConfiguration<Cliente>
    {
        public void Configure(EntityTypeBuilder<Cliente> builder)
        {
            builder.HasKey(c => c.Id);

            builder.Property(c => c.Nome).HasMaxLength(100).IsRequired();
            builder.Property(c => c.Email).HasMaxLength(150).IsRequired();
            builder.Property(c => c.Cpf).HasMaxLength(11).IsRequired();
            builder.Property(c => c.Ativo).IsRequired();
            builder.Property(c => c.DataHoraCriacao).IsRequired();
            builder.Property(c => c.DataHoraUltimaAlteracao).IsRequired();

            builder.HasIndex(c => c.Email).IsUnique();
            builder.HasIndex(c => c.Cpf).IsUnique();
        }
    }
}

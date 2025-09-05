using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientesApp.Domain.Ports.Repositories
{
    /// <summary>
    /// Interface genérica para o repositório
    /// </summary>
    /// <typeparam name="TEntity">Tipo genérico que representa a entidade</typeparam>
    /// <typeparam name="TKey">Tipo genérico que representa o identificador da entidade</typeparam>
    public interface IBaseRepository<TEntity, TKey> : IDisposable
        where TEntity : class
    {
        void Add(TEntity entity);
        void Update(TEntity entity);
        void Delete(TEntity entity);

        List<TEntity> Get(int skip, int take, Func<TEntity, bool> where);

        TEntity? Get(Func<TEntity, bool> where);
        TEntity? GetById(Guid id);

        bool Any(Func<TEntity, bool> where);
    }
}

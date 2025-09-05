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
    /// Repositório genérico para o Entity Framework
    /// </summary>
    public abstract class BaseRepository<TEntity, TKey> (DataContext dataContext) : IBaseRepository<TEntity, TKey>
        where TEntity : class
    {
        public virtual void Add(TEntity entity)
        {
            dataContext.Add(entity);
            dataContext.SaveChanges();
        }

        public virtual void Update(TEntity entity)
        {
            dataContext.Update(entity);
            dataContext.SaveChanges();
        }

        public virtual void Delete(TEntity entity)
        {
            dataContext.Remove(entity);
            dataContext.SaveChanges();
        }

        public virtual List<TEntity> Get(int skip, int take, Func<TEntity, bool> where)
        {
            return dataContext
                    .Set<TEntity>()
                    .Where(where)
                    .Skip(skip).Take(take)
                    .ToList();
        }

        public virtual TEntity? Get(Func<TEntity, bool> where)
        {
            return dataContext
                    .Set<TEntity>()
                    .FirstOrDefault(where);
        }

        public virtual TEntity? GetById(Guid id)
        {
            return dataContext
                    .Set<TEntity>()
                    .Find(id);
        }

        public virtual bool Any(Func<TEntity, bool> where)
        {
            return dataContext
                    .Set<TEntity>()
                    .Any(where);
        }

        public virtual void Dispose()
        {
            dataContext.Dispose();
        }
    }
}

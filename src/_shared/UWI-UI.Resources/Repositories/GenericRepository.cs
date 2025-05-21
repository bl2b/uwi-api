using UWI_UI.Resources.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UWI_UI.Resources.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        IBaseContext _dbContext;

        DbSet<T> _entities;

        public GenericRepository(IBaseContext dbContext)
        {
            _dbContext = dbContext;
        }

        public virtual async Task<T> GetByIdAsync(Guid id)
        {

            return await this.Entities.FindAsync(id); //_dbContext.Set<T>().FindAsync(id);
        }
        public virtual async Task<T> GetByNumberAsync(double number)
        {

            return await this.Entities.FindAsync(number); //_dbContext.Set<T>().FindAsync(id);
        }

        public async Task<IReadOnlyList<T>> ListAllAsync()
        {
            return await this.Entities.ToListAsync(); //_dbContext.Set<T>().ToListAsync();
        }

        public async virtual Task<IReadOnlyList<T>> GetPagedReponseAsync(int page, int size)
        {
            return await this.Entities.Skip((page - 1) * size).Take(size).AsNoTracking().ToListAsync(); //_dbContext.Set<T>().Skip((page - 1) * size).Take(size).AsNoTracking().ToListAsync();
        }

        public async Task<T> AddAsync(T entity)
        {
            await this.Entities.AddAsync(entity); //_dbContext.Set<T>().AddAsync(entity);
            await _dbContext.SaveChangesAsync();

            return entity;
        }
        public int Add(T entity)
        {
            this.Entities.Add(entity); //_dbContext.Set<T>().AddAsync(entity);
            return _dbContext.SaveChanges();
        }
        public int SaveChanges()
        {
            //_dbContext.Entry(entity).State = EntityState.Modified;
            return _dbContext.SaveChanges();
        }

        public async Task SaveChangesAsync()
        {
            //_dbContext.Entry(entity).State = EntityState.Modified;
            await _dbContext.SaveChangesAsync();
        }
        public async Task UpdateAsync(T entity)
        {
            //_dbContext.Entry(entity).State = EntityState.Modified;
            await _dbContext.SaveChangesAsync();
        }

        public async Task DeleteAsync(T entity)
        {
            this.Entities.Remove(entity); //_dbContext.Set<T>().Remove(entity);
            await _dbContext.SaveChangesAsync();
        }

        public int Delete(T entity)
        {
            this.Entities.Remove(entity);
            return _dbContext.SaveChanges();
        }

        public virtual DbSet<T> Entity()
        {
            return this.Entities;
        }

        public IQueryable<T> Table
        {
            get
            {
                //var entity = this.Entities;
                return this.Entities;
            }
        }
        DbSet<T> Entities
        {
            get
            {
                if (_entities == null)
                    _entities = _dbContext.Set<T>();

                return _entities;
            }
        }
        public async Task BeginTransactionAsync()
        {
            await _dbContext.BeginTransactionAsync();
        }

        public async Task CommitTransactionAsync()
        {
            await _dbContext.CommitTransactionAsync();
        }

        public void RollbackTransaction()
        {
            _dbContext.RollbackTransaction();
        }

        public ICollection<T> GetAll()
        {
            return this.Entities.AsEnumerable<T>().ToList();
        }
    }
}

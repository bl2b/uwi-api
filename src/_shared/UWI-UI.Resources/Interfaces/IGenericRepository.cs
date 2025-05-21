using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UWI_UI.Resources.Interfaces
{
    public interface IGenericRepository<T> where T : class
    {
        Task<T> GetByIdAsync(Guid id);
        Task<T> GetByNumberAsync(double number);
        Task<IReadOnlyList<T>> ListAllAsync();
        Task<T> AddAsync(T entity);
        int Add(T entity);
        int SaveChanges();
        Task SaveChangesAsync();
        Task UpdateAsync(T entity);
        Task DeleteAsync(T entity);
        int Delete(T entity);
        Task<IReadOnlyList<T>> GetPagedReponseAsync(int page, int size);
        IQueryable<T> Table { get; }
        DbSet<T> Entity();
        Task BeginTransactionAsync();
        Task CommitTransactionAsync();
        void RollbackTransaction();
        ICollection<T> GetAll();
    }
}

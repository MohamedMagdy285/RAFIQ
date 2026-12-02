using Microsoft.EntityFrameworkCore;
using RAFIQ.Application.Persistence;
using RAFIQ.Domain.Entities;
using RAFIQ.Infrastructure.Persistence.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Infrastructure.Persistence
{
    public class GenericRepository<T> : IGenericRepository<T> where T :BaseEntity
    {
        private readonly RafiqContext _context;

        public GenericRepository(RafiqContext context)
        {
            _context = context;
        }

        #region Static Query
        public async Task AddAsync(T entity)
            => await _context.Set<T>().AddAsync(entity);

        public async Task<IEnumerable<T>> GetAllAsync()
            => await _context.Set<T>().ToListAsync();

        public async Task<T?> GetByIdAsync(int id)
            => await _context.Set<T>().FirstOrDefaultAsync(O => O.Id == id);

        #endregion

        #region Dynamic Query
        public async Task<T?> GetByIdWithSpecAsync(ISpecification<T> spec) 
            => await ApplySpecification(spec).FirstOrDefaultAsync();

        public async Task<IEnumerable<T>> GetAllWithSpecAsync(ISpecification<T> spec)
            => await ApplySpecification(spec).ToListAsync();

        private IQueryable<T> ApplySpecification(ISpecification<T> spec) 
            => SpecificationEvaluator<T>.GetQuery(_context.Set<T>(), spec);
        #endregion
     
    }
}
  

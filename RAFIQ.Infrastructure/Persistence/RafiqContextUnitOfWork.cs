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
    public class RafiqContextUnitOfWork : IUnitOfWork
    {
        private readonly Dictionary<string, object> _repositories = new Dictionary<string, object>();

        private readonly RafiqContext _context;

        public RafiqContextUnitOfWork(RafiqContext context)
        {
            _context = context;
        }

        public IGenericRepository<T> Repository<T>() where T : BaseEntity
        {
            var type = typeof(T).Name;

            if (!_repositories.ContainsKey(type))
                _repositories.Add(type, new GenericRepository<T>(_context));

            return (IGenericRepository<T>)_repositories[type];
        }

        public async Task<int> CompleteAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}

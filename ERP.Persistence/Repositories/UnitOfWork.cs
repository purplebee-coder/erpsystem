using System;
using System.Collections;
using System.Threading;
using System.Threading.Tasks;
using ERP.Application.Interfaces;
using ERP.Persistence.Context;

namespace ERP.Persistence.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ERPDbContext _context;
        private Hashtable _repositories;

        public UnitOfWork(ERPDbContext context)
        {
            _context = context;
        }

        public IGenericRepository<T> Repository<T>() where T : class
        {
            if (_repositories == null)
                _repositories = new Hashtable();

            var type = typeof(T).Name;

            if (!_repositories.ContainsKey(type))
            {
                var repositoryType = typeof(GenericRepository<>);
                var repositoryInstance = Activator.CreateInstance(repositoryType.MakeGenericType(typeof(T)), _context);
                _repositories.Add(type, repositoryInstance);
            }

            return (IGenericRepository<T>)_repositories[type];
        }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}

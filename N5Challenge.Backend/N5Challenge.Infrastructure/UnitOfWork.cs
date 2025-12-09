using N5Challenge.Domain.Interfaces;
using N5Challenge.Infrastructure.Data;
using N5Challenge.Infrastructure.Repositories;
using System.Threading;
using System.Threading.Tasks;

namespace N5Challenge.Infrastructure
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
            Permissions = new PermissionRepository(_context);
            PermissionTypes = new PermissionTypeRepository(_context);
        }

        public IPermissionRepository Permissions { get; private set; }
        public IPermissionTypeRepository PermissionTypes { get; private set; }

        public async Task<int> CompleteAsync(CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}

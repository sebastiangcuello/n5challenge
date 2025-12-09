using N5Challenge.Domain.Entities;
using N5Challenge.Domain.Interfaces;
using N5Challenge.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace N5Challenge.Infrastructure.Repositories
{
    public class PermissionRepository : Repository<Permission>, IPermissionRepository
    {
        public PermissionRepository(ApplicationDbContext context) : base(context)
        {
        }

        public new async Task<IEnumerable<Permission>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Permissions
                .Include(p => p.PermissionType)
                .ToListAsync(cancellationToken);
        }
    }
}

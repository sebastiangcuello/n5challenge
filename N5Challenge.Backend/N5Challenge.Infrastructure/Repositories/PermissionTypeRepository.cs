using N5Challenge.Domain.Entities;
using N5Challenge.Domain.Interfaces;
using N5Challenge.Infrastructure.Data;

namespace N5Challenge.Infrastructure.Repositories
{
    public class PermissionTypeRepository : Repository<PermissionType>, IPermissionTypeRepository
    {
        public PermissionTypeRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}

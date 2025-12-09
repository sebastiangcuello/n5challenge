using System;
using System.Threading;
using System.Threading.Tasks;

namespace N5Challenge.Domain.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IPermissionRepository Permissions { get; }
        IPermissionTypeRepository PermissionTypes { get; } 
        Task<int> CompleteAsync(CancellationToken cancellationToken = default);
    }
}

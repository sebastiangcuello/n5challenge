using System.Threading;
using System.Threading.Tasks;
using N5Challenge.Domain.Entities;

namespace N5Challenge.Domain.Interfaces
{
    public interface IElasticSearchService
    {
        Task IndexPermissionAsync(Permission permission, CancellationToken cancellationToken = default);
    }
}

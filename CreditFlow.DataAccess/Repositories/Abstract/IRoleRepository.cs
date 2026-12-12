using System.Threading;
using System.Threading.Tasks;
using CreditFLow.Domain.Entities.Auth;

namespace CreditFlow.DataAccess.Repositories.Abstract
{
    public interface IRoleRepository : IBaseRepository<Role>
    {
        Task<Role> GetByNameAsync(string name, CancellationToken cancellationToken = default);
    }
}

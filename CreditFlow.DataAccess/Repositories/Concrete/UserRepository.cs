using CreditFlow.DataAccess.Repositories.Abstract;
using CreditFLow.Domain.Entities.Auth;
using Microsoft.EntityFrameworkCore;

namespace CreditFlow.DataAccess.Repositories.Concrete
{
    public class UserRepository : BaseRepository<User>, IUserRepository
    {
        public UserRepository(CreditFlowDbContext context) : base(context) { }

        public Task<User> GetByUsernameOrEmailAsync(string usernameOrEmail, CancellationToken cancellationToken = default)
        {
            return Set.Include(x => x.Role).FirstOrDefaultAsync(x => !x.IsDeleted &&
                (x.Username == usernameOrEmail || x.Email == usernameOrEmail), cancellationToken);
        }

        public Task<bool> ExistsByEmailOrUsernameAsync(string email, string username, CancellationToken cancellationToken = default)
        {
            return Set.AnyAsync(x => !x.IsDeleted &&
                (x.Email == email || x.Username == username), cancellationToken);
        }
    }
}

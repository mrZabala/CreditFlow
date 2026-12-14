using CreditFlow.DataAccess.Repositories.Abstract;
using CreditFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CreditFlow.DataAccess.Repositories.Concrete
{
    public class ClientRepository : BaseRepository<Client>, IClienteRepository
    {
        public ClientRepository(CreditFlowDbContext context) : base(context) { }

        public async Task<bool> ExistsByDocumentNumberAsync(
            string normalizedDocumentNumber,
            int? excludeId = null,
            CancellationToken cancellationToken = default)
        {
            var query = Context.Clients
                .AsNoTracking()
                .Where(c => !c.IsDeleted && c.DocumentNumber == normalizedDocumentNumber);

            if (excludeId.HasValue)
            {
                query = query.Where(c => c.Id != excludeId.Value);
            }

            return await query.AnyAsync(cancellationToken);
        }

        public async Task<bool> ExistsByEmailAsync(
            string normalizedEmail,
            int? excludeId = null,
            CancellationToken cancellationToken = default)
        {
            var query = Context.Clients
                .AsNoTracking()
                .Where(c => !c.IsDeleted && c.Email.ToLower() == normalizedEmail.ToLower());

            if (excludeId.HasValue)
            {
                query = query.Where(c => c.Id != excludeId.Value);
            }

            return await query.AnyAsync(cancellationToken);
        }

        public async Task<Client?> GetByDocumentNumberAsync(
            string normalizedDocumentNumber,
            CancellationToken cancellationToken = default)
        {
            return await Context.Clients
                .AsNoTracking()
                .FirstOrDefaultAsync(c => !c.IsDeleted && c.DocumentNumber == normalizedDocumentNumber, cancellationToken);
        }

        public async Task<bool> HasActiveLoansAsync(int clientId, CancellationToken cancellationToken = default)
        {
            return await Context.Loans
                .AsNoTracking()
                .AnyAsync(l => !l.IsDeleted && l.ClientId == clientId && l.RemainingBalance > 0, cancellationToken);
        }
    }
}

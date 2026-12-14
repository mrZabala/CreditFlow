using CreditFlow.Domain.Entities;

namespace CreditFlow.DataAccess.Repositories.Abstract
{
    public interface IClienteRepository : IBaseRepository<Client>
    {
        Task<bool> ExistsByDocumentNumberAsync(string normalizedDocumentNumber, int? excludeId = null, CancellationToken cancellationToken = default);
        Task<bool> ExistsByEmailAsync(string normalizedEmail, int? excludeId = null, CancellationToken cancellationToken = default);
        Task<Client?> GetByDocumentNumberAsync(string normalizedDocumentNumber, CancellationToken cancellationToken = default);
        Task<bool> HasActiveLoansAsync(int clientId, CancellationToken cancellationToken = default);
    }
}

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CreditFlow.BussinesLogic.Dtos.Collections;
namespace CreditFlow.BussinesLogic.Services.Abstract
{
    public interface ICollectionService 
    { 
        Task<CollectionActionResponseDto> GetByIdAsync(int id, CancellationToken cancellationToken = default); 
        Task<IReadOnlyList<CollectionActionResponseDto>> GetByLoanAsync(int loanId, CancellationToken cancellationToken = default);
        Task<CollectionActionResponseDto> CreateAsync(CreateCollectionActionDto request, CancellationToken cancellationToken = default); }
}

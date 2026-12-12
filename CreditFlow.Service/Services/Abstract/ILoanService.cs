using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CreditFlow.BussinesLogic.Dtos.Loans;
namespace CreditFlow.BussinesLogic.Services.Abstract
{
    public interface ILoanService 
    { 
        Task<LoanResponseDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<LoanResponseDto>> GetAllAsync(CancellationToken cancellationToken = default); 
        Task<LoanResponseDto> CreateAsync(CreateLoanDto request, CancellationToken cancellationToken = default); 
    }
}

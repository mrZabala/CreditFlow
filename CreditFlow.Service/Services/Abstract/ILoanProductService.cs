using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CreditFlow.BussinesLogic.Dtos.LoanProducts;
namespace CreditFlow.BussinesLogic.Services.Abstract
{
    public interface ILoanProductService 
    { 
        Task<LoanProductResponseDto> GetByIdAsync(int id, CancellationToken cancellationToken = default); 
        Task<IReadOnlyList<LoanProductResponseDto>> GetAllAsync(CancellationToken cancellationToken = default); 
    }
}

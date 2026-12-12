using CreditFlow.BussinesLogic.Dtos.Payments;
namespace CreditFlow.BussinesLogic.Services.Abstract
{
    public interface IPaymentService
    {
        Task<PaymentResponseDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<PaymentResponseDto> CreateAsync(CreatePaymentDto request, CancellationToken cancellationToken = default);
    }
}

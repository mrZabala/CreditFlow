using AutoMapper;
using CreditFlow.BussinesLogic.Dtos.Payments;
using CreditFLow.Domain.Entities;
namespace CreditFlow.BussinesLogic.Profiles
{
    public class PaymentProfile : Profile { public PaymentProfile() { CreateMap<Payment, PaymentResponseDto>(); CreateMap<CreatePaymentDto, Payment>(); } }
}

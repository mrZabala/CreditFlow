using AutoMapper;
using CreditFlow.BussinesLogic.Dtos.Installments;
using CreditFlow.BussinesLogic.Dtos.Loans;
using CreditFlow.Domain.Entities;
namespace CreditFlow.BussinesLogic.Profiles
{
    public class LoanProfile : Profile 
    { 
        public LoanProfile() 
        { 
            CreateMap<Loan, LoanResponseDto>(); 
            CreateMap<Installment, InstallmentResponseDto>(); 
            CreateMap<CreateLoanDto, Loan>(); 
        }
    }
}

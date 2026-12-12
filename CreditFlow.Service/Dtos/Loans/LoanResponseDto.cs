using System;
using System.Collections.Generic;
using CreditFlow.Common.Enums;
using CreditFlow.BussinesLogic.Dtos.Installments;
namespace CreditFlow.BussinesLogic.Dtos.Loans
{
    public class LoanResponseDto 
    { 
        public int Id { get; set; } 
        public string LoanNumber { get; set; } 
        public int ClientId { get; set; } 
        public decimal PrincipalAmount { get; set; } 
        public decimal TotalAmount { get; set; } 
        public decimal RemainingBalance { get; set; } 
        public LoanStatus Status { get; set; } 
        public DateTime DisbursementDate { get; set; } 
        public List<InstallmentResponseDto> Installments { get; set; } 
    }
}

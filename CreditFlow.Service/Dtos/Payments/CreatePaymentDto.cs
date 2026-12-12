using System;
using CreditFlow.Common.Enums;
namespace CreditFlow.BussinesLogic.Dtos.Payments
{
    public class CreatePaymentDto 
    { 
        public int LoanId { get; set; } 
        public DateTime PaymentDate { get; set; } 
        public decimal TotalPaid { get; set; } 
        public PaymentMethod PaymentMethod { get; set; } 
        public string ReferenceNumber { get; set; } 
    }
}

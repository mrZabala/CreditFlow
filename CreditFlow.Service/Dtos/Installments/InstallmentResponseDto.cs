using System;
using CreditFlow.Common.Enums;
namespace CreditFlow.BussinesLogic.Dtos.Installments
{
    public class InstallmentResponseDto 
    { 
        public int Id { get; set; } 
        public int InstallmentNumber { get; set; } 
        public DateTime DueDate { get; set; } 
        public decimal TotalDue { get; set; } 
        public decimal AmountPaid { get; set; } 
        public InstallmentStatus Status { get; set; } 
    }
}

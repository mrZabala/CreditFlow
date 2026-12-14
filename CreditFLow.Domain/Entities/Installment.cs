using System;
using CreditFlow.Common.Enums;

namespace CreditFlow.Domain.Entities
{
    public class Installment : BaseEntity
    {
        public int LoanId { get; set; }
        public Loan Loan { get; set; }
        public int InstallmentNumber { get; set; }
        public DateTime DueDate { get; set; }
        public decimal PrincipalAmount { get; set; }
        public decimal InterestAmount { get; set; }
        public decimal LateFeeAmount { get; set; }
        public decimal TotalDue { get; set; }
        public decimal AmountPaid { get; set; }
        public DateTime? PaidDate { get; set; }
        public InstallmentStatus Status { get; set; }
    }
}

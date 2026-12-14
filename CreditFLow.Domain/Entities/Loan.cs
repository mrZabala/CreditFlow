using System;
using System.Collections.Generic;
using CreditFlow.Common.Enums;

namespace CreditFlow.Domain.Entities
{
    public class Loan : BaseEntity
    {
        public string LoanNumber { get; set; }
        public int ClientId { get; set; }
        public Client Client { get; set; }
        public int LoanProductId { get; set; }
        public LoanProduct LoanProduct { get; set; }
        public decimal PrincipalAmount { get; set; }
        public decimal InterestRate { get; set; }
        public decimal LateFeeRate { get; set; }
        public int TermMonths { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal RemainingBalance { get; set; }
        public DateTime DisbursementDate { get; set; }
        public DateTime FirstPaymentDate { get; set; }
        public LoanStatus Status { get; set; }
        public List<Installment> Installments { get; set; }
    }
}

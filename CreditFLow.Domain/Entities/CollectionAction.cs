using System;
using CreditFlow.Common.Enums;

namespace CreditFlow.Domain.Entities
{
    public class CollectionAction : BaseEntity
    {
        public int LoanId { get; set; }
        public Loan Loan { get; set; }
        public DateTime ActionDate { get; set; }
        public CollectionChannel Channel { get; set; }
        public CollectionOutcome Outcome { get; set; }
        public string Notes { get; set; }
        public DateTime? PromiseDate { get; set; }
        public decimal? PromisedAmount { get; set; }
    }
}

using System;
using System.Collections.Generic;
using CreditFlow.Common.Enums;

namespace CreditFLow.Domain.Entities
{
    public class Payment : BaseEntity
    {
        public string ReceiptNumber { get; set; }
        public int LoanId { get; set; }
        public Loan Loan { get; set; }
        public DateTime PaymentDate { get; set; }
        public decimal TotalPaid { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        public string ReferenceNumber { get; set; }
        public List<PaymentAllocation> Allocations { get; set; }
    }
}

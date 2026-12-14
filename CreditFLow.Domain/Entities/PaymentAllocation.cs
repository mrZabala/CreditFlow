namespace CreditFlow.Domain.Entities
{
    public class PaymentAllocation : BaseEntity
    {
        public int PaymentId { get; set; }
        public Payment Payment { get; set; }
        public int InstallmentId { get; set; }
        public Installment Installment { get; set; }
        public decimal AppliedToLateFee { get; set; }
        public decimal AppliedToInterest { get; set; }
        public decimal AppliedToPrincipal { get; set; }
    }
}

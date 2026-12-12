namespace CreditFLow.Domain.Entities
{
    public class LoanProduct : BaseEntity
    {
        public string Name { get; set; }
        public decimal DefaultInterestRate { get; set; }
        public decimal LateFeeRate { get; set; }
        public int MinTermMonths { get; set; }
        public int MaxTermMonths { get; set; }
    }
}

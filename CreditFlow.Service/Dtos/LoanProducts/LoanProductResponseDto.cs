namespace CreditFlow.BussinesLogic.Dtos.LoanProducts
{
    public class LoanProductResponseDto 
    { 
        public int Id { get; set; } 
        public string Name { get; set; } 
        public decimal DefaultInterestRate { get; set; } 
        public decimal LateFeeRate { get; set; } 
        public int MinTermMonths { get; set; } 
        public int MaxTermMonths { get; set; } 
    }
}

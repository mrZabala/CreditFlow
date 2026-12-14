using CreditFlow.Common.Enums;

namespace CreditFlow.Domain.Entities
{
    public class Client : BaseEntity
    {
        public string DocumentNumber { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public decimal MonthlyIncome { get; set; }
        public decimal CreditLimit { get; set; }
        public RiskLevel RiskLevel { get; set; }
    }
}

using System;

namespace CreditFlow.Common.Helpers
{
    public static class CalculationHelper
    {
        public static decimal RoundCurrency(decimal amount) => Math.Round(amount, 2, MidpointRounding.AwayFromZero);

        public static decimal CalculateFixedInstallment(decimal principal, decimal monthlyRatePercent, int months)
        {
            if (months <= 0) return 0;
            if (monthlyRatePercent <= 0) return RoundCurrency(principal / months);
            double r = (double)(monthlyRatePercent / 100m);
            double factor = Math.Pow(1 + r, months);
            double quota = (double)principal * (r * factor) / (factor - 1);
            return RoundCurrency((decimal)quota);
        }

        public static decimal CalculateLateFee(decimal overdueAmount, decimal monthlyLateFeeRatePercent, int overdueDays)
        {
            if (overdueDays <= 0 || overdueAmount <= 0 || monthlyLateFeeRatePercent <= 0) return 0;
            decimal dailyRate = (monthlyLateFeeRatePercent / 100m) / 30m;
            return RoundCurrency(overdueAmount * dailyRate * overdueDays);
        }
    }
}

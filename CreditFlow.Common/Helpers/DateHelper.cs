using System;

namespace CreditFlow.Common.Helpers
{
    public static class DateHelper
    {
        public static int GetOverdueDays(DateTime dueDate, DateTime? referenceDate = null)
        {
            var refDate = (referenceDate ?? DateTime.UtcNow).Date;
            var days = (refDate - dueDate.Date).Days;
            return days > 0 ? days : 0;
        }

        public static DateTime AddMonthsSafe(DateTime startDate, int months)
        {
            return startDate.AddMonths(months);
        }
    }
}

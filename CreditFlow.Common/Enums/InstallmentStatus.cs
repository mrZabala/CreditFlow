using System.ComponentModel;

namespace CreditFlow.Common.Enums
{
    public enum InstallmentStatus
    {
        [Description("Pendiente")] Pending = 1,
        [Description("Pagada Parcial")] PartiallyPaid = 2,
        [Description("Pagada")] Paid = 3,
        [Description("Vencida")] Overdue = 4
    }
}

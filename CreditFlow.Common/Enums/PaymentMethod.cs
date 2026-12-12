using System.ComponentModel;

namespace CreditFlow.Common.Enums
{
    public enum PaymentMethod
    {
        [Description("Efectivo")] Cash = 1,
        [Description("Transferencia")] Transfer = 2,
        [Description("Tarjeta")] Card = 3,
        [Description("Depósito")] Deposit = 4
    }
}

using System.ComponentModel;

namespace CreditFlow.Common.Enums
{
    public enum RiskLevel
    {
        [Description("Bajo")] Low = 1,
        [Description("Medio")] Medium = 2,
        [Description("Alto")] High = 3,
        [Description("Bloqueado")] Blocked = 4
    }
}

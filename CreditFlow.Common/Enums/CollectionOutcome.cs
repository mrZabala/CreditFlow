using System.ComponentModel;

namespace CreditFlow.Common.Enums
{
    public enum CollectionOutcome
    {
        [Description("Promesa de Pago")] PromiseToPay = 1,
        [Description("Sin Contacto")] NoContact = 2,
        [Description("Negativa de Pago")] RefusalToPay = 3,
        [Description("Acuerdo de Reestructuración")] Restructuring = 4
    }
}

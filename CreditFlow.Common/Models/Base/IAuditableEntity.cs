using System;

namespace CreditFlow.Common.Models.Base
{
    public interface IAuditableEntity
    {
        DateTime CreationDate { get; set; }
        DateTime? ModificationDate { get; set; }
        string CreateBy { get; set; }
        string ModifiedBy { get; set; }
    }
}

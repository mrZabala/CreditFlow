using CreditFlow.Common.Models.Base;
using System;
using System.ComponentModel.DataAnnotations;

namespace CreditFLow.Domain.Entities
{
    public abstract class BaseEntity : IAuditableEntity
    {
        [Key]
        public int Id { get; set; }
        public DateTime CreationDate { get; set; }
        public bool Active { get; set; } = true;
        public bool IsDeleted { get; set; } = false;
        public DateTime? ModificationDate { get; set; }
        public string CreateBy { get; set; }
        public string ModifiedBy { get; set; }

    }
}

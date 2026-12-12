using System.Collections.Generic;

namespace CreditFLow.Domain.Entities.Auth
{
    public class Role : BaseEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public ICollection<User> Users { get; set; } = new List<User>();
    }
}

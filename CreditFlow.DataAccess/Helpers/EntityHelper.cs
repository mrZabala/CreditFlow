using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace CreditFlow.DataAccess.Helpers
{
    public static class EntityHelper
    {
        public static bool HasProp(EntityEntry entry, string propName)
        {
            return entry.Metadata.FindProperty(propName) != null;
        }

        public static void TrySet(EntityEntry entry, string propName, object value)
        {
            if (HasProp(entry, propName))
            {
                entry.Property(propName).CurrentValue = value;
            }
        }
    }
}

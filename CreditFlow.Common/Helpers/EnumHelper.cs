using System;
using System.ComponentModel;
using System.Reflection;

namespace CreditFlow.Common.Helpers
{
    public static class EnumHelper
    {
        public static string GetDescription(this Enum value)
        {
            if (value == null) return string.Empty;
            FieldInfo field = value.GetType().GetField(value.ToString());
            if (field == null) return value.ToString();
            var attr = field.GetCustomAttribute<DescriptionAttribute>();
            return attr != null ? attr.Description : value.ToString();
        }

        public static T ToEnum<T>(this int value) where T : struct, Enum
        {
            return Enum.IsDefined(typeof(T), value) ? (T)(object)value : default;
        }
    }
}

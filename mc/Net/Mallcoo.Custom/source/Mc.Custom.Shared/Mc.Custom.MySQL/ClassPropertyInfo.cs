using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MySQL
{
    public class ClassPropertyInfo
    {
        public string Name { get; set; }
        public System.Reflection.PropertyInfo PropertyInfo { get; set; }
        public Dictionary<Type, object> Attributes { get; set; }
        public bool HasAttribute(Type type)
        {
            if (Attributes != null)
            {
                if (Attributes.ContainsKey(type))
                {
                    return true;
                }
            }
            return false;
        }
        public string GetValue(object entity)
        {
            var value = PropertyInfo.GetValue(entity);
            switch (Type.GetTypeCode(PropertyInfo.PropertyType))
            {
                case TypeCode.Byte:
                case TypeCode.Int16:
                case TypeCode.Int32:
                case TypeCode.Int64:
                case TypeCode.Single:
                case TypeCode.Double:
                case TypeCode.Decimal:
                    return value.ToString();
                case TypeCode.DateTime:
                    return $"'{((DateTime)value).ToString("yyyy-MM-dd HH:mm:ss")}'";
                case TypeCode.Boolean:
                    return (bool)value ? "1" : "0";
                default:
                    return $"'{value + ""}'";
            }
        }
    }
}

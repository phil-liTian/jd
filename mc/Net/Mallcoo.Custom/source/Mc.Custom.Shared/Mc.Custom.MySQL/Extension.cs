using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MySQL
{
    public static class Extension
    {
        public static string ToSQLVarchar(this string str)
        {
            if (string.IsNullOrEmpty(str))
            {
                return "NULL";
            }
            else
            {
                str = str.Replace("'", "\\'");
                return $"'{str}'";
            }
        }
        public static string ToSQLDateTime(this DateTime time)
        {
            return time.ToString("yyyy-MM-dd HH:mm:ss");
        }

        public static List<ClassPropertyInfo> GetPropertyInfos(this List<ClassPropertyInfo> classPropertyInfos, params Type[] excludeAttributes)
        {
            var result = new List<ClassPropertyInfo>();
            classPropertyInfos.ForEach((o) =>
            {
                bool flag = true;
                foreach (var item in excludeAttributes)
                {
                    if (o.HasAttribute(item))
                    {
                        flag = false;
                        break;
                    }
                }
                if (flag)
                {
                    result.Add(o);
                }
            });
            return result;
        }
    }
}

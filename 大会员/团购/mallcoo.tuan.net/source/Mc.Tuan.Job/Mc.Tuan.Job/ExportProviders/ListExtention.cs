using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Code;

namespace Mc.Tuan.Job.ExportProviders
{
    public static class ListExtention
    {
        static readonly ConcurrentDictionary<Type, List<PropertyInfo>> Fields = new ConcurrentDictionary<Type, List<PropertyInfo>>();
        public static DataTable ToDataTable<T>(this IEnumerable<T> list, Dictionary<string, string> mapper)
        {
            var table = new DataTable();

            foreach (var key in mapper.Keys)
            {
                table.Columns.Add(key, typeof(string));
            }

            foreach (var gc in list)
            {
                DataRow row = table.NewRow();
                foreach (var item in mapper)
                {
                    row[item.Key] = GetFieldValue(typeof(T), item.Value, gc);
                }
                //添加行 
                table.Rows.Add(row);
            }

            return table;
        }

        static string GetFieldValue(Type type, string fieldName, object gc)
        {
            var field = GetFieldInfo(type, fieldName);
            var value = field?.GetValue(gc);
            if (value == null)
                return "";
            if (value is DateTime)
            {
                var time = (DateTime)value;
                return time == DateTime.MinValue ? "" : time.ToString("yyyy-MM-dd HH:mm:ss");
            }
            if (value is System.Enum)
            {
                try
                {
                    return ((System.Enum)value).GetDesc();
                }
                catch
                {
                    return "未知枚举";
                }

            }
            return value.ToString();
        }

        static PropertyInfo GetFieldInfo(Type type, string fieldName)
        {
            if (!Fields.ContainsKey(type))
            {
                Fields[type] = type.GetProperties(BindingFlags.Public | BindingFlags.Instance).ToList();
            }
            return Fields[type].FirstOrDefault(c => c.Name == fieldName);
        }
    }
}

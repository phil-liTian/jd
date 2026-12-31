using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Reflection;
using System.Text;
using Mc.PayCenter.Entity;

namespace Mc.PayCenter.BaseRepository
{
    public static class TypeExpression
    {
        /// <summary>
        /// 插入语句字典
        /// </summary>
        static readonly ConcurrentDictionary<Type, string> InsertSqlDic = new ConcurrentDictionary<Type, string>();
        static readonly ConcurrentDictionary<Type, string> UpdateSqlDic = new ConcurrentDictionary<Type, string>();
        /// <summary>
        /// 表名字典
        /// </summary>
        static readonly ConcurrentDictionary<Type, string> TableNameDic = new ConcurrentDictionary<Type, string>();
        static readonly ConcurrentDictionary<Type, List<PropertyInfo>> AllProperties = new ConcurrentDictionary<Type, List<PropertyInfo>>();

        public static string GetInsertSql(this Type type)
        {
            string sql;
            if (InsertSqlDic.TryGetValue(type, out sql))
                return sql;
            var properties = GetProperties(type);
            var fields = properties.Select(a => $"`{a.Name}`");
            var fieldStr = $"({string.Join(",", fields)})";
            var paramers = properties.Select(a => $"@{a.Name}");
            var paramStr = $"({string.Join(",", paramers)})";
            sql = $"insert into {GetTableName(type)} {fieldStr} values {paramStr}";
            InsertSqlDic[type] = sql;
            return sql;
        }
        public static string GetUpdateSql(this Type type)
        {
            string sql;
            if (UpdateSqlDic.TryGetValue(type, out sql))
                return sql;
            var properties = GetProperties(type).Where(a => !a.GetCustomAttributes<KeyAttribute>().Any());
            StringBuilder sb = new StringBuilder($"update {GetTableName(type)} set ");
            var whereSql = " where id=@Id ";
            if (type.GetInterface(nameof(IVersion)) != null)
            {
                properties = properties.Where(a => a.Name != "Version");
                sb.Append(" version =(`version`+1), ");
                whereSql += " And `version`=@Version";
            }
            foreach (var pro in properties)
            {
                sb.Append($"{pro.Name}=@{pro.Name},");
            }

            sql = sb.ToString().TrimEnd(',') + whereSql;
            UpdateSqlDic[type] = sql;
            return sql;
        }

        public static string GetTableName(this Type type)
        {
            string name;
            if (TableNameDic.TryGetValue(type, out name))
                return name;
            name = type.GetCustomAttributes<TableAttribute>().FirstOrDefault()?.Name ?? type.Name;
            TableNameDic[type] = name;
            return name;
        }

        private static List<PropertyInfo> GetProperties(Type type)
        {
            List<PropertyInfo> propertyInfos;
            if (AllProperties.TryGetValue(type, out propertyInfos))
                return propertyInfos;
            propertyInfos = type.GetProperties(BindingFlags.Public | BindingFlags.Instance).ToList();
            List<PropertyInfo> result = new List<PropertyInfo>();
            foreach (var item in propertyInfos)
            {
                bool scaffold = false;
                var customAttributes = item.GetCustomAttributes(false);
                foreach (var attrItem in customAttributes)
                {
                    var attr = attrItem as System.Attribute;
                    if (attr.GetType() == typeof(System.ComponentModel.DataAnnotations.ScaffoldColumnAttribute))
                    {
                        scaffold = true;
                    }
                }
                if (!scaffold)
                {
                    result.Add(item);
                }
            }
            AllProperties[type] = result;
            return result;
        }
    }
}

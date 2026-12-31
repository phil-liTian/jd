using Dapper.Contrib.Extensions;
using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Reflection;
using System.Text;

namespace Mc.CardVoucher.Repository.Ado
{
    public static class AdoTypeHelper
    {
        public const string EqualCompare = "=";
        public const string LessThanCompare = "<";
        public const string InCompare = "in";

        static ConcurrentDictionary<Type, string> _insertSql = new ConcurrentDictionary<Type, string>();
        static ConcurrentDictionary<Type, string> _updateSql = new ConcurrentDictionary<Type, string>();

        static AdoTypeHelper()
        {
            SqlMapperExtensions.TableNameMapper = GetTableName;
            SqlMapperExtensions.GetDatabaseType = c => "mysqlconnection";
        }
        public static string GetMySqlColumns(Type type)
        {
            return string.Join(",", GetDataProperties(type).Select(p => GetMySqlColumnName(p.Name)));
        }

        public static string GetMySqlColumnName(string name)
        {
            return $"`{name}`";
        }

        public static string GetMySqlParmeterName(string name)
        {
            return $"@{name}";
        }

        public static string GetMySqlColumnNameEqualValue(string name)
        {
            return GetMySqlCondition(name, EqualCompare);
        }

        public static string GetMySqlCondition(string name, string compare)
        {
            return $"{GetMySqlColumnName(name)}{compare}{GetMySqlParmeterName(name)}";
        }

        public static string GetBySql(Type type, string byColName, string columns)
        {
            return $"select {columns} from {GetTableName(type)} where {GetMySqlColumnNameEqualValue(byColName)}";
        }

        public static string GetInSql(Type type, string inColName, string columns)
        {
            return $"select {columns} from {GetTableName(type)} where {GetMySqlCondition(inColName, InCompare)}";
        }

        public static string InsertSql(Type type)
        {
            string sql = null;
            if (_insertSql.TryGetValue(type, out sql))
                return sql;
            sql = GenerateInsertSql(type);
            _insertSql.TryAdd(type, sql);
            return sql;
        }

        public static string UpdateSql(Type type)
        {
            string sql = null;
            if (_updateSql.TryGetValue(type, out sql))
                return sql;
            sql = GenerateUpdateSql(type);
            _updateSql.TryAdd(type, sql);
            return sql;
        }

        static string GenerateInsertSql(Type type)
        {
            var ps = GetDataProperties(type);
            return $"insert into {GetTableName(type)} ({string.Join(",", ps.Select(p => GetMySqlColumnName(p.Name)))}) values ({string.Join(",", ps.Select(p => GetMySqlParmeterName(p.Name)))});";
        }

        static string GenerateUpdateSql(Type type)
        {
            var ps = GetDataProperties(type);
            var idProperty = ps.First(p => p.Name.ToLower() == "id");
            var psExcludeId = ps.Where(p => p != idProperty);
            StringBuilder builder = new StringBuilder($"update {GetTableName(type)} set ");
            builder.Append(string.Join(",", psExcludeId.Select(p => GetMySqlColumnNameEqualValue(p.Name))));
            builder.Append($" where {GetMySqlColumnNameEqualValue(idProperty.Name)}");
            return builder.ToString();
        }

        public static string GetTableName(Type type)
        {
            return $"`{type.Name.ToLower()}`";
        }

        static PropertyInfo[] GetDataProperties(Type type)
        {
            return type.GetProperties(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public);
        }
    }
}

using Mc.Custom.Entity.MySQL;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MySQL
{
    public class BaseRepository_MySQL<TEntity, TKey>
        where TEntity : class, new()
    {
        protected readonly string ConnectionString;
        protected readonly SQLClient SQLClient;
        protected string CollectionName;
        private static Dictionary<string, List<ClassPropertyInfo>> PropertyCache = new Dictionary<string, List<ClassPropertyInfo>>();
        protected ClassPropertyInfo Key;
        /// <summary>
        /// key 原始属性名，value 属性信息
        /// </summary>
        protected List<ClassPropertyInfo> PropertyInfos;
        protected Dictionary<string, string> ElementNameDic;
        public BaseRepository_MySQL(string connectionString, string collectionName = null)
        {
            ConnectionString = connectionString;
            SQLClient = new SQLClient(ConnectionString);
            if (collectionName == null)
            {
                CollectionName = typeof(TEntity).Name;
                if (typeof(TEntity).CustomAttributes != null)
                {
                    var _dic = typeof(TEntity).GetCustomAttributes(true).ToDictionary(o => o.GetType());
                    if (_dic.ContainsKey(typeof(TableAttribute)))
                    {
                        CollectionName = (_dic[typeof(TableAttribute)] as TableAttribute).Name;
                    }
                }
            }
            else
            {
                CollectionName = collectionName;
            }

            PropertyInfos = GetProperties(typeof(TEntity));
            Key = PropertyInfos.Find(o => o.Attributes != null && o.Attributes.ContainsKey(typeof(System.ComponentModel.DataAnnotations.KeyAttribute)));
            ElementNameDic = PropertyInfos.ToDictionary(o => o.PropertyInfo.Name, o => o.Name);
        }

        public virtual async Task<TEntity> InsertAsync(TEntity entity, bool isTracing = false)
        {
            if (entity == null)
            {
                return entity;
            }
            var insertElements = PropertyInfos.GetPropertyInfos(typeof(KeyAttribute), typeof(NotMappedAttribute), typeof(ReadOnlyAttribute)).ToList();
            var elements = new List<string>();
            var values = new List<string>();
            insertElements.ForEach((o) =>
            {
                elements.Add($"`{o.Name}`");
                values.Add(o.GetValue(entity));
            });
            var sql = $"INSERT INTO `{CollectionName}` ({string.Join(",", elements)}) VALUES ({string.Join(",", values)});";
            await ExecuteNonQueryAsync(sql);
            if (isTracing)
            {
                //获取自增ID
                var dt = await SQLClient.ExecuteQueryAsync("SELECT LAST_INSERT_ID();");
                if (dt != null && dt.Rows.Count > 0)
                {
                    Key.PropertyInfo.SetValue(entity, Convert.ChangeType(dt.Rows[0][0], Key.PropertyInfo.PropertyType));
                }
            }
            return entity;
        }
        public virtual async Task InsertAsync(IEnumerable<TEntity> entitys, int insertPageSize = 1000)
        {
            if (entitys == null || entitys.Count() == 0)
            {
                return;
            }
            var insertElements = PropertyInfos.GetPropertyInfos(typeof(KeyAttribute), typeof(NotMappedAttribute), typeof(ReadOnlyAttribute)).ToList();
            var elements = new List<string>();
            insertElements.ForEach((o) =>
            {
                elements.Add($"`{o.Name}`");
            });

            var sqlInsertHead = $"INSERT INTO `{CollectionName}` ({string.Join(",", elements)}) VALUES ";

            int index = 0;
            int takeCount = 0;
            do
            {
                var _takeList = entitys.Skip(index).Take(insertPageSize);
                takeCount = _takeList.Count();
                index += takeCount;
                List<string> sqlValues = new List<string>();
                foreach (var item in _takeList)
                {
                    var values = new List<string>();
                    insertElements.ForEach((o) =>
                    {
                        values.Add(o.GetValue(item));
                    });
                    sqlValues.Add($"({string.Join(",", values)})");
                }
                var sql = $"{sqlInsertHead} {string.Join(",", sqlValues)};";
                await ExecuteNonQueryAsync(sql);
            } while (index < entitys.Count());
        }
        public virtual async Task UpdateAsync(TEntity entity, List<Expression<Func<TEntity, object>>> updateElements, Expression<Func<TEntity, bool>> expressionWhere = null)
        {
            var setElements = PropertyInfos.GetPropertyInfos(typeof(KeyAttribute), typeof(NotMappedAttribute), typeof(ReadOnlyAttribute)).ToList();
            var setSqlElements = new List<string>();
            updateElements.ForEach((o) =>
            {
                if (o.Body is MemberExpression memberExpression)
                {
                    var property = PropertyInfos.FirstOrDefault(p => p.Name == ElementNameDic[memberExpression.Member.Name]);
                    setSqlElements.Add($"`{property.Name}`={property.GetValue(entity)}");
                }
            });
            string whereSql;
            if (expressionWhere == null)
            {
                whereSql = $"`{Key.Name}`={Key.GetValue(entity)}";
            }
            else
            {
                whereSql = LambdaExpression.ResolveWhereToSQL(expressionWhere, setElements.ToDictionary(o => o.PropertyInfo.Name, o => o.Name));
            }
            var sql = $"UPDATE `{CollectionName}` SET {string.Join(",", setSqlElements)} WHERE {whereSql};";
            await ExecuteNonQueryAsync(sql);
        }
        public virtual async Task UpdateAsync(TEntity entity, List<KeyValuePair<string, string>> updateElements, Expression<Func<TEntity, bool>> expressionWhere = null)
        {
            var setElements = PropertyInfos.GetPropertyInfos(typeof(KeyAttribute), typeof(NotMappedAttribute), typeof(ReadOnlyAttribute)).ToList();
            var setSqlElements = new List<string>();
            updateElements.ForEach((o) =>
            {
                setSqlElements.Add($"`{o.Key}`={o.Value}");
            });
            string whereSql;
            if (expressionWhere == null)
            {
                whereSql = $"`{Key.Name}`={Key.GetValue(entity)}";
            }
            else
            {
                whereSql = LambdaExpression.ResolveWhereToSQL(expressionWhere, setElements.ToDictionary(o => o.PropertyInfo.Name, o => o.Name));
            }
            var sql = $"UPDATE `{CollectionName}` SET {string.Join(",", setSqlElements)} WHERE {whereSql};";
            await ExecuteNonQueryAsync(sql);
        }
        public virtual async Task UpdateAsync(TEntity entity, Expression<Func<TEntity, bool>> expressionWhere = null)
        {
            var setElements = PropertyInfos.GetPropertyInfos(typeof(KeyAttribute), typeof(NotMappedAttribute), typeof(ReadOnlyAttribute)).ToList();
            var setSqlElements = new List<string>();
            setElements.ForEach((o) =>
            {
                setSqlElements.Add($"`{o.Name}`={o.GetValue(entity)}");
            });
            string whereSql;
            if (expressionWhere == null)
            {
                whereSql = $"`{Key.Name}`={Key.GetValue(entity)}";
            }
            else
            {
                whereSql = LambdaExpression.ResolveWhereToSQL(expressionWhere, setElements.ToDictionary(o => o.PropertyInfo.Name, o => o.Name));
            }
            var sql = $"UPDATE `{CollectionName}` SET {string.Join(",", setSqlElements)} WHERE {whereSql};";
            await ExecuteNonQueryAsync(sql);
        }


        /// <summary>
        /// 新增或更新记录 - 需单独实现
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public virtual Task InsertOrUpdateAsync(TEntity entity)
        {
            throw new NotImplementedException();
        }
        /// <summary>
        /// 新增或更新记录 - 需单独实现
        /// </summary>
        /// <param name="entitys"></param>
        /// <param name="insertPageSize"></param>
        /// <returns></returns>
        public virtual Task InsertOrUpdateAsync(IEnumerable<TEntity> entitys, int insertPageSize = 1000)
        {
            throw new NotImplementedException();
        }

        protected async Task<int> ExecuteNonQueryAsync(string sql)
        {
            return await SQLClient.ExecuteNonQueryAsync(sql);
        }
        public async Task<DataTable> ExecuteQueryAsync(string whereSql, string orderbySql = null)
        {
            string sql;
            var elementSql = string.Join(",", GetMySQLElements());
            if (string.IsNullOrEmpty(orderbySql))
            {
                sql = $"SELECT {elementSql} FROM `{CollectionName}` WHERE {whereSql};";
            }
            else
            {
                sql = $"SELECT {elementSql} FROM `{CollectionName}` WHERE {whereSql} ORDER BY {orderbySql};";
            }
            return await SQLClient.ExecuteQueryAsync(sql);
        }
        public async Task<DataTable> ExecutePageQueryAsync(string whereSql, string orderbySql = null, int skip = 0, int limit = 100)
        {
            string sql;
            var elementSql = string.Join(",", GetMySQLElements());
            if (string.IsNullOrEmpty(orderbySql))
            {
                //sql = $"SELECT {elementSql} FROM `{CollectionName}` WHERE {whereSql} LIMIT {skip},{limit};";
                sql = $"SELECT {elementSql} FROM `{CollectionName}` AS a INNER JOIN (SELECT id FROM `{CollectionName}` WHERE {whereSql} ORDER BY id LIMIT {skip},{limit}) AS b USING(id) ORDER BY id;";
            }
            else
            {
                sql = $"SELECT {elementSql} FROM `{CollectionName}` AS a INNER JOIN (SELECT id FROM `{CollectionName}` WHERE {whereSql} ORDER BY {orderbySql} LIMIT {skip},{limit}) AS b USING(id) ORDER BY {orderbySql};";
            }
            return await SQLClient.ExecuteQueryAsync(sql);
        }

        /// <summary>
        /// 是否存在符合条件的记录
        /// </summary>
        /// <param name="expression"></param>
        /// <returns></returns>
        public async Task<bool> ExistAsync(Expression<Func<TEntity, bool>> expression)
        {
            string where = LambdaExpression.ResolveWhereToSQL(expression, ElementNameDic);
            string sql = $"SELECT COUNT({Key.Name}) FROM `{CollectionName}` WHERE {where};";

            var dt = await SQLClient.ExecuteQueryAsync(sql);
            if (dt != null && dt.Rows.Count > 0)
            {
                return Convert.ToInt64(dt.Rows[0][0]) > 0;
            }
            return false;
        }

        public virtual async Task<TEntity> FindAsync(Expression<Func<TEntity, bool>> expression)
        {
            var list = await GetListPageAsync(expression, pageIndex: 1, pageSize: 1);
            if (list != null && list.Count > 0)
            {
                return list.FirstOrDefault();
            }
            return null;
        }

        public async Task<List<TEntity>> GetListAsync(Expression<Func<TEntity, bool>> expression, Expression<Func<TEntity, Object>> expressionOrderBy = null)
        {
            List<TEntity> result = new List<TEntity>();
            string where = LambdaExpression.ResolveWhereToSQL(expression, ElementNameDic);
            string orderBy;
            if (expressionOrderBy == null)
            {
                orderBy = null;
            }
            else
            {
                orderBy = LambdaExpression.ResolveElementToString(expressionOrderBy, ElementNameDic);
            }
            DataTable data = await ExecuteQueryAsync(where, orderBy);
            foreach (DataRow row in data.Rows)
            {
                result.Add(ConvertToModel(row));
            }
            return result;
        }
        public async Task<List<TEntity>> GetListPageAsync(Expression<Func<TEntity, bool>> expression, Expression<Func<TEntity, Object>> expressionOrderBy = null, int pageIndex = 1, int pageSize = 10)
        {
            if (pageIndex < 1)
            {
                pageIndex = 1;
            }
            List<TEntity> result = new List<TEntity>();
            string where = LambdaExpression.ResolveWhereToSQL(expression, ElementNameDic);
            string orderBy;
            if (expressionOrderBy == null)
            {
                orderBy = null;
            }
            else
            {
                orderBy = LambdaExpression.ResolveElementToString(expressionOrderBy, ElementNameDic);
            }
            DataTable data = await ExecutePageQueryAsync(where, orderBy, (pageIndex - 1) * pageSize, pageSize);
            foreach (DataRow row in data.Rows)
            {
                result.Add(ConvertToModel(row));
            }
            return result;
        }

        public virtual TEntity ConvertToModel(DataRow row)
        {
            TEntity entity = System.Activator.CreateInstance<TEntity>();
            var properties = GetProperties(typeof(TEntity));
            foreach (var item in properties)
            {
                if (row.Table.Columns.Contains(item.Name))
                {
                    var _t = row[item.Name];
                    if (_t != null && !Convert.IsDBNull(_t))
                    {
                        if (item.PropertyInfo.PropertyType == typeof(Boolean))
                        {
                            item.PropertyInfo.SetValue(entity, Convert.ToSByte(row[item.Name]) == 1);
                        }
                        else
                        {
                            //try
                            //{
                            item.PropertyInfo.SetValue(entity, row[item.Name]);
                            //}
                            //catch
                            //{
                            //    throw new Exception();
                            //}
                        }
                    }
                }
                //Convert.ChangeType(row[item.Name], item.PropertyType);
            }
            return entity;
        }

        protected List<ClassPropertyInfo> GetProperties(Type type)
        {
            if (!PropertyCache.ContainsKey(type.FullName))
            {
                var properties = type.GetProperties();
                var classProperties = new List<ClassPropertyInfo>();
                foreach (var item in properties)
                {
                    var classPropertyInfo = new ClassPropertyInfo() { Name = item.Name, PropertyInfo = item };
                    var attributes = item.GetCustomAttributes(true);
                    if (attributes.Length > 0)
                    {
                        classPropertyInfo.Attributes = item.GetCustomAttributes(true).ToDictionary(o => o.GetType());

                        if (classPropertyInfo.Attributes.ContainsKey(typeof(NotMappedAttribute)))
                        {
                            continue;
                        }
                        if (classPropertyInfo.Attributes.ContainsKey(typeof(ColumnAttribute)))
                        {
                            classPropertyInfo.Name = (classPropertyInfo.Attributes[typeof(ColumnAttribute)] as ColumnAttribute).Name;
                        }
                    }
                    classProperties.Add(classPropertyInfo);
                }
                PropertyCache.Add(type.FullName, classProperties);
            }
            return PropertyCache[type.FullName];
        }

        protected virtual List<string> GetMySQLElements(params Type[] excludeAttributes)
        {
            var elements = new List<string>();
            foreach (var item in PropertyInfos)
            {
                bool flag = true;
                foreach (var attribute in excludeAttributes)
                {
                    if (item.HasAttribute(attribute))
                    {
                        flag = false;
                        break;
                    }
                }
                if (flag)
                {
                    if (item.HasAttribute(typeof(ColumnAttribute)))
                    {
                        elements.Add((item.Attributes[typeof(ColumnAttribute)] as ColumnAttribute).Name);
                    }
                    else
                    {
                        elements.Add(item.Name);
                    }
                }
            }
            return elements;
        }
    }
    public class BaseRepositoryWithDelete_MySQL<TEntity, TKey> : BaseRepository_MySQL<TEntity, TKey>
        where TEntity : BaseMySQLEntity<TKey>, new()
    {
        public BaseRepositoryWithDelete_MySQL(string connectionString, string collectionName = null) : base(connectionString, collectionName)
        {

        }
        public async Task DeleteAsync(TKey id, bool isSoft = true)
        {
            string sql;
            if (isSoft)
            {
                sql = $"UPDATE `{CollectionName}` SET is_delete=1 WHERE `{Key.Name}`='{id}'";
            }
            else
            {
                sql = $"DELETE FROM {CollectionName} WHERE `{Key.Name}`='{id}';";
            }
            await ExecuteNonQueryAsync(sql);
        }
        public async Task DeleteAsync(Expression<Func<TEntity, bool>> expressionWhere, bool isSoft = true)
        {
            var whereSql = LambdaExpression.ResolveWhereToSQL(expressionWhere, ElementNameDic);
            string sql;
            if (isSoft)
            {
                sql = $"UPDATE `{CollectionName}` SET is_delete=1 WHERE {whereSql}";
            }
            else
            {
                sql = $"DELETE FROM {CollectionName} WHERE {whereSql};";
            }
            await ExecuteNonQueryAsync(sql);
        }
    }
}

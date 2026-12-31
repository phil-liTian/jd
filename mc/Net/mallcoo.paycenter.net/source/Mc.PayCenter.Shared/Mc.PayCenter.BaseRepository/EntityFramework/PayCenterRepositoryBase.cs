using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;

namespace Mc.PayCenter.BaseRepository.EntityFramework
{
    public class PayCenterRepositoryBase<TEntity> where TEntity : class
    {
        /// <summary>
        /// 插入数据
        /// 如果是事务性提交，最后一步要SaveChanges()
        /// </summary>
        /// <param name="entity">需要插入的实体</param>
        /// <returns></returns>
        public async Task<bool> InsertAsync(TEntity entity)
        {
            using (var conn = new PayCenterConnection())
            {
                return await conn.InsertAsync(entity);
            }
        }
        /// <summary>
        /// 更新数据
        /// 如果是事务性提交，最后一步要SaveChanges()
        /// </summary>
        /// <param name="entity">需要更新的实体</param>
        /// <returns></returns>
        public async Task<bool> UpdateAsync(TEntity entity)
        {
            using (var conn = new PayCenterConnection())
            {
                return await conn.UpdateAsync(entity);
            }
        }

        public async Task<TEntity> GetAsync<TKey>(TKey id)
        {
            using (var conn = new PayCenterConnection())
            {
                return await conn.GetAsync<TEntity, TKey>(id).ConfigureAwait(false);
            }
        }

        public async Task<TEntity> GetOne(string fields, string whereSql, string sort, object paramer)
        {
            using (var conn = new PayCenterConnection())
            {
                return await conn.GetOne<TEntity>(fields, whereSql, sort, paramer);
            }
        }

        public async Task<IEnumerable<TEntity>> GetPage(string fields, string whereSql, string sort, object paramer, int pageSize,
            int pageIndex)
        {
            using (var conn = new PayCenterConnection())
            {
                return await conn.GetList<TEntity>(fields, whereSql, sort, paramer, pageIndex, pageSize);
            }
        }

        public async Task<IEnumerable<TEntity>> GetList(string fields, string whereSql, string sort, object paramer)
        {
            using (var conn = new PayCenterConnection())
            {
                return await conn.GetList<TEntity>(fields, whereSql, sort, paramer);
            }
        }
        public async Task<IEnumerable<TEntity>> GetList(string fields, string whereSql, string sort, object paramer, int limit)
        {
            using (var conn = new PayCenterConnection())
            {
                return await conn.GetList<TEntity>(fields, whereSql, sort, paramer, limit);
            }
        }

        public async Task<bool> Exists(string whereSql, object paramer)
        {
            using (var conn = new PayCenterConnection())
            {
                return await conn.Exists<TEntity>(whereSql, paramer);
            }
        }

        public static string GetMySqlColumns(System.Type entity)
        {
            return string.Join(",", GetDataProperties(entity).Select(p => GetMySqlColumnName(p.Name)));
        }

        static PropertyInfo[] GetDataProperties(System.Type type)
        {
            PropertyInfo[] propertyInfos = type.GetProperties(System.Reflection.BindingFlags.DeclaredOnly | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public);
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
            return result.ToArray();
        }

        public static string GetMySqlColumnName(string name)
        {
            return $"`{name}`";
        }
    }
}

using MongoDB.Driver;
using MongoDB.Repository;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Repository.LappUser
{
    /// <summary>
    /// 猫酷商场库
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public abstract class BaseRepository_SP_Mall_Mongo<TEntity, TKey> : MongoRepository<TEntity, TKey>
        where TEntity : class, IEntity<TKey>, new()
    {
        const string dbName = "Mallcoo";
        const string configNode = "MongoDB_PP_Mall";

        /// <summary>
        /// App配置信息
        /// </summary>
        public BaseRepository_SP_Mall_Mongo(ReadPreference readPreference = null)
            : base(dbName, configNode, readPreference)
        { }

        /// <summary>
        /// 获取列表（分页）
        /// </summary>
        /// <param name="count"></param>
        /// <param name="query"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public List<TEntity> GetPageList(out long count, IOrderedQueryable<TEntity> query, bool isPagging = true, int pageIndex = 1, int pageSize = 10)
        {
            count = query.Count();
            if (isPagging)
            {
                List<TEntity> list = query.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();
                return list;
            }
            else
            {
                List<TEntity> list = query.ToList();
                return list;
            }
        }
    }
}

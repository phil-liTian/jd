using System.Collections.Generic;
using System.Linq;

using MongoDB.Repository;
using Repository.IEntity;

namespace Mc.OpenPlatform.Repository
{
    /// <summary>
    /// 猫酷商场库
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public abstract class BaseRepository_Mongo<TEntity, TKey> : MongoRepository<TEntity, TKey>
        where TEntity : class, IEntity<TKey>, new()
    {
        const string dbName = "OAuth";
        const string configNode = "MongoDB_SP_Mall.OAuth";

        /// <summary>
        /// App配置信息
        /// </summary>
        public BaseRepository_Mongo()
            : base(dbName, configNode)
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

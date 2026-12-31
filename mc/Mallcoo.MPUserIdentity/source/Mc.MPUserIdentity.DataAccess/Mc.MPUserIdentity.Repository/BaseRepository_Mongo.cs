using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using MongoDB.Repository;
using Repository.IEntity;
using MongoDB.Driver;

namespace Mc.MPUserIdentity.Repository
{
    /// <summary>
    /// 猫酷商场库
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public abstract class BaseRepository_Mongo<TEntity, TKey> : MongoRepository<TEntity, TKey>
        where TEntity : class, IEntity<TKey>, new()
    {
        const string dbName = "Mallcoo";
        private static string connString = System.Configuration.ConfigurationManager.ConnectionStrings["MongoDB_Mall.MPuserIdentity"].ConnectionString;
        private static readonly MongoSequence sequence = new MongoSequence() { SequenceName = "Sequence", CollectionName = "CollectionName", IncrementID = "IncrementID" };
        /// <summary>
        /// App配置信息
        /// </summary>
        public BaseRepository_Mongo()
            // : base(connString, dbName, null, null, sequence)
            : base(connString: connString, dbName: dbName, sequence: sequence)
        { }
        
        /// <summary>
        /// 获取列表（分页）
        /// </summary>
        /// <param name="count"></param>
        /// <param name="query"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public List<TEntity> GetPageList(out long count, FilterDefinition<TEntity> filter, bool isPagging = true, int pageIndex = 1, int pageSize = 10, SortDefinition<TEntity> sort = null)
        {
            count = Count(filter);
            if (isPagging)
            {
                List<TEntity> list = GetList(filter, sort: sort, limit: pageSize, skip: (pageIndex - 1) * pageSize).ToList();
                return list;
            }
            else
            {
                List<TEntity> list = GetList(filter, sort: sort);
                return list;
            }
        }
    }

    /// <summary>
    /// 调用另一库数据
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public abstract class BaseRepository_OtherMongo<TEntity, TKey> : MongoRepository<TEntity, TKey>
        where TEntity : class, IEntity<TKey>, new()
    {
        const string dbName = "Mallcoo";
        private static string connString = System.Configuration.ConfigurationManager.ConnectionStrings["MongoDB_Mall.OtherMPuserIdentity"].ConnectionString;
        private static readonly MongoSequence sequence = new MongoSequence() { SequenceName = "Sequence", CollectionName = "CollectionName", IncrementID = "IncrementID" };
        /// <summary>
        /// App配置信息
        /// </summary>
        public BaseRepository_OtherMongo()
            : base(connString:connString, dbName:dbName, sequence:sequence)
        { }

        /// <summary>
        /// 获取列表（分页）
        /// </summary>
        /// <param name="count"></param>
        /// <param name="query"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public List<TEntity> GetPageList(out long count, FilterDefinition<TEntity> filter, bool isPagging = true, int pageIndex = 1, int pageSize = 10, SortDefinition<TEntity> sort = null)
        {
            count = Count(filter);
            if (isPagging)
            {
                List<TEntity> list = GetList(filter, sort: sort, limit: pageSize, skip: (pageIndex - 1) * pageSize).ToList();
                return list;
            }
            else
            {
                List<TEntity> list = GetList(filter, sort: sort);
                return list;
            }
        }
    }

}

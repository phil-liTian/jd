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
    /// 猫酷Menu库
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public abstract class BaseMenuRepo_SP_Mall_Mongo<TEntity, TKey> : MongoRepository<TEntity, TKey>
        where TEntity : class, IEntity<TKey>, new()
    {
        const string dbName = "SP_Mall_MPUserIdentity";
        private static string connString = System.Configuration.ConfigurationManager.ConnectionStrings["MongoDB_Mall.MPuserIdentity"].ConnectionString;
        private static readonly MongoSequence sequence = new MongoSequence() { SequenceName = "Sequence", CollectionName = "CollectionName", IncrementID = "IncrementID" };
        /// <summary>
        /// App配置信息
        /// </summary>
        public BaseMenuRepo_SP_Mall_Mongo()
            : base(connString: connString, dbName: dbName, sequence: sequence)
        { }

        ///// <summary>
        ///// 获取列表（分页）
        ///// </summary>
        ///// <param name="count"></param>
        ///// <param name="query"></param>
        ///// <param name="pageIndex"></param>
        ///// <param name="pageSize"></param>
        ///// <returns></returns>
        //public List<TEntity> GetPageList(out long count, IOrderedQueryable<TEntity> query, bool isPagging = true, int pageIndex = 1, int pageSize = 10)
        //{
        //    count = query.Count();
        //    if (isPagging)
        //    {
        //        List<TEntity> list = query.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();
        //        return list;
        //    }
        //    else
        //    {
        //        List<TEntity> list = query.ToList();
        //        return list;
        //    }
        //}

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

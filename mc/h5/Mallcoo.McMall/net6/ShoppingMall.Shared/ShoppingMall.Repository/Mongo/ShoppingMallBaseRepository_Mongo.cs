using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Repository.IEntity;
using System.Linq.Expressions;
using MongoDB.Driver;
using MallCoo.Framework.MongoDB;
using System.Configuration;

namespace ShoppingMall.Repository.Mongo
{
    /// <summary>
    /// 电商库 - 同步
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public abstract class ShoppingMallBaseRepository_Mongo<TEntity, TKey> : MongoBaseRepository<TEntity, TKey>
        where TEntity : class, IEntity<TKey>, new()
    {
        const string dbName = "MallcooShoppingMall";
        //const string configNode = "MongoDB_MallcooShoppingMall";
        //private static string connString = System.Configuration.ConfigurationManager.ConnectionStrings["MongoDB_Mallcoo"].ConnectionString;
        private static string connString = ConfigurationManager.AppSettings["MongoDB_Mallcoo"]??"";
        private static readonly MongoSequence sequence = new MongoSequence() { SequenceName = "Sequence", CollectionName = "CollectionName", IncrementID = "IncrementID" };

        /// <summary>
        /// App配置信息
        /// </summary>
        public ShoppingMallBaseRepository_Mongo(ReadPreference readPreference = null, WriteConcern writeConcern = null)
            : base(connString, dbName,sequence:sequence)
        { }

        /// <summary>
        /// 查询数据 分页或所有
        /// </summary>
        /// <param name="count"></param>
        /// <param name="filterPredicate">查询条件</param>
        /// <param name="orderby">排序</param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页多少条数据</param>
        /// <param name="ifPaging"></param>
        /// <returns></returns>
        public List<TEntity> GetPageList(FilterDefinition<TEntity> filter, int pageIndex = 1, int pageSize = 10, SortDefinition<TEntity> sort = null)
        {
            int limit = pageSize;
            int skip = (pageIndex - 1) * pageSize;
            return this.GetList(filter, null, sort, limit, skip);
        }
    }

    /// <summary>
    /// 电商库 - 异步
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public abstract class ShoppingMallBaseRepositoryAsync_Mongo<TEntity, TKey> : MongoBaseRepository<TEntity, TKey>
        where TEntity : class, IEntity<TKey>, new()
    {
        const string dbName = "MallcooShoppingMall";
        //const string configNode = "MongoDB_MallcooShoppingMall";
        //private static string connString = System.Configuration.ConfigurationManager.ConnectionStrings["MongoDB_Mallcoo"].ConnectionString;
        private static string connString = ConfigurationManager.AppSettings["MongoDB_Mallcoo"] ?? "";
        private static readonly MongoSequence sequence = new MongoSequence() { SequenceName = "Sequence", CollectionName = "CollectionName", IncrementID = "IncrementID" };

        /// <summary>
        /// App配置信息
        /// </summary>
        public ShoppingMallBaseRepositoryAsync_Mongo(ReadPreference readPreference = null, WriteConcern writeConcern = null)
            : base(connString, dbName, sequence: sequence)
        { }

        /// <summary>
        /// 查询数据 分页或所有
        /// </summary>
        /// <param name="count"></param>
        /// <param name="filterPredicate">查询条件</param>
        /// <param name="orderby">排序</param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页多少条数据</param>
        /// <param name="ifPaging"></param>
        /// <returns></returns>
        public async Task<List<TEntity>> GetPageList(FilterDefinition<TEntity> filter, int pageIndex = 1, int pageSize = 10, SortDefinition<TEntity> sort = null)
        {
            int limit = pageSize;
            int skip = (pageIndex - 1) * pageSize;
            return await this.GetListAsync(filter, null, sort, limit, skip);
        }
    }
}

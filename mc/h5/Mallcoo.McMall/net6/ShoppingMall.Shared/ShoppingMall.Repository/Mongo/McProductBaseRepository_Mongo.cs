using MallCoo.Framework.MongoDB;
using MongoDB.Driver;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Repository.Mongo
{
    /// <summary>
    /// 商品中心
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public abstract class McProductBaseRepository_Mongo<TEntity, TKey> : MongoBaseRepository<TEntity, TKey>
          where TEntity : class, IEntity<TKey>, new()
    {

        const string dbName = "shopping_product";
        //private static string connString = System.Configuration.ConfigurationManager.ConnectionStrings["MongoDB_MallcooProduct"].ConnectionString;
        private static string connString = ConfigurationManager.AppSettings["MongoDB_MallcooProduct"]??"";
        private static readonly MongoSequence sequence = new MongoSequence() { SequenceName = "_Sequence", CollectionName = "_id", IncrementID = "IncID" };

        /// <summary>
        /// App配置信息
        /// </summary>
        public McProductBaseRepository_Mongo(ReadPreference readPreference = null, WriteConcern writeConcern = null)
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
        public List<TEntity> GetPageList(FilterDefinition<TEntity> filter, int pageIndex = 1, int pageSize = 10, SortDefinition<TEntity> sort = null)
        {
            int limit = pageSize;
            int skip = (pageIndex - 1) * pageSize;
            return this.GetList(filter, null, sort, limit, skip);
        }
    }
}

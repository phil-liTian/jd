using MongoDB.Driver;
using MongoDB.Repository;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WuYue.WeChat.Entity;

namespace WuYue.WeChat.Repository.Mongo
{
    /// <summary>
    /// 基础信息库
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public class MallcooStatisticsBaseRepository_Mongo<TEntity, TKey> : StatisticsBaseRepository_Mongo<TEntity, TKey>
        where TEntity : BaseWeChatStatisticsEntity<TKey>, IEntity<TKey>, new()
    {
        private static readonly string connString = System.Configuration.ConfigurationManager.ConnectionStrings["MongoDB_MallcooStatistics"].ConnectionString;
        private static readonly string dbName = "MallcooStatistics";
        private static readonly MongoSequence sequence = new MongoSequence();

        /// <summary>
        /// 构造函数
        /// </summary>
        public MallcooStatisticsBaseRepository_Mongo(string dbName = "MallcooStatistics", string collectionName = null)
            : base(connString, dbName, collectionName, null, null, sequence)
        {

        }

        public async Task<Tuple<long, List<TEntity>>> GetListPageAsync(
            FilterDefinition<TEntity> filter = null,
            SortDefinition<TEntity> sort = null,
            SortType sortType = SortType.Ascending,
            int pageIndex = 1,
            int pageSize = 5)
        {
            if (pageIndex < 1)
            {
                pageIndex = 1;
            }
            filter = filter ?? FilterDefinition<TEntity>.Empty;
            var count = await CountAsync(filter);
            var list = await GetListAsync(filter: filter, sort: sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<long, List<TEntity>>(count, list);
        }
        public async Task<Tuple<long, List<TEntity>>> GetListPageAsync(
            System.Linq.Expressions.Expression<Func<TEntity, bool>> whereExp,
            System.Linq.Expressions.Expression<Func<TEntity, object>> sortExp = null,
            SortType sortType = SortType.Ascending,
            int pageIndex = 1,
            int pageSize = 5)
        {
            if (pageIndex < 1)
            {
                pageIndex = 1;
            }
            var count = await CountAsync(whereExp);
            var list = await GetListAsync(filterExp: whereExp, sortExp: sortExp, sortType: sortType, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<long, List<TEntity>>(count, list);
        }
    }
}

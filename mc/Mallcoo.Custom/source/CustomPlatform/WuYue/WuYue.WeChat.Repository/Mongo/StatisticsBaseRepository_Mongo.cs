using MongoDB.Bson;
using MongoDB.Driver;
using MongoDB.Repository;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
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
    public class StatisticsBaseRepository_Mongo<TEntity, TKey> : MongoRepositoryAsync<TEntity, TKey>, IStatisticsBaseRepository_Mongo<TEntity>
        where TEntity : BaseWeChatStatisticsEntity<TKey>, IEntity<TKey>, new()
    {
        private static readonly MongoSequence sequence = new MongoSequence();

        /// <summary>
        /// 构造函数
        /// </summary>
        public StatisticsBaseRepository_Mongo(string connString, string dbName, string collectionName = null, WriteConcern writeConcern = null, ReadPreference readPreference = null, MongoSequence sequence = null)
            : base(connString, dbName, collectionName, writeConcern, readPreference, sequence)
        {

        }

        public virtual new async Task<List<TEntity>> GetListAsync(Expression<Func<TEntity, bool>> filterExp = null, Expression<Func<TEntity, object>> includeFieldExp = null, Expression<Func<TEntity, object>> sortExp = null, SortType sortType = SortType.Ascending, int limit = 0, int skip = 0, BsonValue hint = null, ReadPreference readPreference = null)
        {
            return await base.GetListAsync(filterExp, includeFieldExp, sortExp, sortType, limit, skip, hint, readPreference);
        }
        public virtual new async Task<List<TEntity>> GetListAsync(FilterDefinition<TEntity> filter, ProjectionDefinition<TEntity, TEntity> projection = null, SortDefinition<TEntity> sort = null, int limit = 0, int skip = 0, BsonValue hint = null, ReadPreference readPreference = null)
        {
            return await base.GetListAsync(filter, projection, sort, limit, skip, hint, readPreference);
        }

        public virtual async Task<List<TEntity>> GetListAsync(List<long> mallIds, DateTime date)
        {
            var filter = Filter.In(o => o.MallID, mallIds);
            filter = Filter.And(filter, Filter.Where(o => o.Date == date));
            return await GetListAsync(filter: filter);
        }
        public virtual async Task<List<TEntity>> GetListAsync(List<long> mallIds, DateTime startDate, DateTime endDate)
        {
            var filter = Filter.In(o => o.MallID, mallIds);
            filter = Filter.And(filter, Filter.Where(o => o.Date >= startDate));
            filter = Filter.And(filter, Filter.Where(o => o.Date <= endDate));
            return await GetListAsync(filter: filter);
        }
        public virtual async Task<List<TEntity>> GetListAsync(long mallId, DateTime date)
        {
            var filter = Filter.Where(o => o.MallID == mallId);
            filter = Filter.And(filter, Filter.Where(o => o.Date == date));
            return await GetListAsync(filter: filter);
        }
        public virtual async Task<List<TEntity>> GetListAsync(long mallId, DateTime startDate, DateTime endDate)
        {
            var filter = Filter.Where(o => o.MallID == mallId);
            filter = Filter.And(filter, Filter.Where(o => o.Date >= startDate));
            filter = Filter.And(filter, Filter.Where(o => o.Date <= endDate));
            return await GetListAsync(filter: filter);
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

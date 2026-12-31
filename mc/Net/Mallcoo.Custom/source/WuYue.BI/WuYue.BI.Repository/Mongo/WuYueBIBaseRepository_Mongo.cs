using MongoDB.Bson;
using MongoDB.Driver;
using MongoDB.Repository;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using WuYue.BI.Entity;

namespace WuYue.BI.Repository.Mongo
{
    public class WuYueBIBaseRepository_Mongo<TEntity, TKey> : MongoRepositoryAsync<TEntity, TKey>
        where TEntity : class, IEntity<TKey>, new()
    {
        private static readonly string connString = ConfigurationManager.ConnectionStrings["MongoDB_WuYue_BI"].ConnectionString;
        private static readonly string dbName = "SP_WuYue_BI";
        private static readonly MongoSequence sequence = new MongoSequence();

        /// <summary>
        /// 构造函数
        /// </summary>
        public WuYueBIBaseRepository_Mongo()
            : base(connString, dbName, null, null, null, sequence)
        {

        }

        public async Task<Tuple<long, List<TEntity>>> GetListPageAsync(
            FilterDefinition<TEntity> filter = null,
            SortDefinition<TEntity> sort = null,
            SortType sortType = SortType.Ascending,
            int pageIndex = 1,
            int pageSize = 5
            )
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
            int pageSize = 5
            )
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

    public class WuYueBIWithIsDelBaseRepository_Mongo<TEntity, TKey> : WuYueBIBaseRepository_Mongo<TEntity, TKey>
        where TEntity : BaseParkInfo, IEntity<TKey>, new()
    {
        public Task<List<TEntity>> GetListAsync(FilterDefinition<TEntity> filter, ProjectionDefinition<TEntity, TEntity> projection = null, SortDefinition<TEntity> sort = null, int limit = 0, int skip = 0)
        {
            var isdelFilter = Filter.Exists(o => o.IsDel, false);
            isdelFilter = Filter.Or(isdelFilter, Filter.Ne(o => o.IsDel, true));

            filter = Filter.And(filter, isdelFilter);
            return base.GetListAsync(filter, projection, sort, limit, skip);
        }
    }
}

using MongoDB.Bson;
using MongoDB.Driver;
using MongoDB.Repository;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.BaseRepository.Mongo
{
    /// <summary>
    /// 基础信息库
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public class CustomBaseRepository_Mongo<TEntity, TKey> : MongoRepositoryAsync<TEntity, TKey>
        where TEntity : class, IEntity<TKey>, new()
    {
        private static readonly string connString = System.Configuration.ConfigurationManager.ConnectionStrings["MongoDB_SP_Mall"].ConnectionString;
        private static readonly string dbName = "SP_Custom";
        private static readonly MongoSequence sequence = new MongoSequence();

        /// <summary>
        /// 构造函数
        /// </summary>
        public CustomBaseRepository_Mongo(string dbName = "SP_Custom", string collectionName = null)
            : base(connString, dbName, collectionName, null, null, sequence)
        {

        }

        public async Task<Tuple<List<TEntity>, long>> TupleList(FilterDefinition<TEntity> filter, SortDefinition<TEntity> sort = null, int pageIndex = 1, int pageSize = 10, ProjectionDefinition<TEntity, TEntity> projection = null, BsonValue hint = null, ReadPreference readPreference = null)
        {
            long count = await CountAsync(filter);
            var result = await GetListAsync(filter, projection, sort, pageSize, (pageIndex - 1) * pageSize, hint, readPreference);
            return new Tuple<List<TEntity>, long>(result, count);
        }
        public async Task<Tuple<List<TEntity>, long>> TupleList(Expression<Func<TEntity, bool>> filter = null, Expression<Func<TEntity, object>> includeFieldExp = null, Expression<Func<TEntity, object>> sort = null, SortType sortType = SortType.Ascending, BsonValue hint = null, ReadPreference readPreference = null, int pageIndex = 1, int pageSize = 10)
        {
            long count = await CountAsync(filter);
            var result = await GetListAsync(filter, includeFieldExp, sort, sortType, pageSize, (pageIndex - 1) * pageSize, hint, readPreference);
            return new Tuple<List<TEntity>, long>(result, count);
        }

        public async Task<Dictionary<TKey, TEntity>> GetDicAsync(FilterDefinition<TEntity> filter, SortDefinition<TEntity> sort = null, int pageIndex = 1, int pageSize = 10, ProjectionDefinition<TEntity, TEntity> projection = null, BsonValue hint = null, ReadPreference readPreference = null)
        {
            var list = await GetListAsync(filter, projection, sort, pageSize, (pageIndex - 1) * pageSize, hint, readPreference);
            if (list != null)
            {
                return list.ToDictionary(o => o.ID);
            }
            return null;
        }

        public async Task<Dictionary<TKey, TEntity>> GetDicAsync(Expression<Func<TEntity, bool>> filter = null, Expression<Func<TEntity, object>> includeFieldExp = null, Expression<Func<TEntity, object>> sort = null, SortType sortType = SortType.Ascending, BsonValue hint = null, ReadPreference readPreference = null, int pageIndex = 1, int pageSize = 10)
        {
            var list = await GetListAsync(filter, includeFieldExp, sort, sortType, pageSize, (pageIndex - 1) * pageSize, hint, readPreference);
            if (list != null)
            {
                return list.ToDictionary(o => o.ID);
            }
            return null;
        }
    }

    /// <summary>
    /// 基础信息库
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public class ConfigBaseRepository_Mongo<TEntity, TKey> : MongoRepositoryAsync<TEntity, TKey>
        where TEntity : class, IEntity<TKey>, new()
    {
        private static readonly string connString = System.Configuration.ConfigurationManager.ConnectionStrings["MongoDB_Config"].ConnectionString;
        private static readonly MongoSequence sequence = new MongoSequence();

        /// <summary>
        /// 构造函数
        /// </summary>
        public ConfigBaseRepository_Mongo(string dbName = "SP_CustomV2", string collectionName = null)
            : base(connString, dbName, collectionName, null, null, sequence)
        {

        }

        /// <summary>
        /// 构造函数
        /// </summary>
        public ConfigBaseRepository_Mongo(): base(connString, "SP_CustomV2", null, null, null, sequence)
        {

        }
        public async Task InsertAsyncV2(TEntity entity, WriteConcern writeConcern = null)
        {
            if (entity is IAutoIncr)
            {
                await CreateIncIDAsync(entity).ConfigureAwait(continueOnCapturedContext: false);
            }
            await GetCollection(writeConcern).InsertOneAsync(entity).ConfigureAwait(continueOnCapturedContext: false);
        }

    }
}

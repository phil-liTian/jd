using MallCoo.Framework.MongoDB;
using Mc.PayCenter.Data;
using MongoDB.Driver;
using Repository.IEntity;
using System.Linq.Expressions;

namespace Mc.PayCenter.BaseRepository.Mongo
{
    public class BaseRepositoryAsync<TEntity, TKey> : MongoBaseRepository<TEntity, TKey>, IMongoRepository<TEntity, TKey> where TEntity : class, IEntity<TKey>, new()
    {
        public BaseRepositoryAsync(string connStirng, string db) : base(connStirng, db)
        {

        }

        public async Task<bool> InsertAsync(TEntity t)
        {
            await base.InsertAsync(t,WriteConcern.Acknowledged);
            return true;
        }

        public async Task<TEntity> GetAsync(TKey id,ReadPreference readPreference=null)
        {
            return await base.GetAsync(id:id,readPreference:readPreference).ConfigureAwait(false);
        }

        public async Task InsertOrUpdateAsync(TEntity t, bool isUpsert = true)
        {
            if (!string.IsNullOrEmpty(t.ID?.ToString()))
            {
                var filter = Filter.Eq("ID", t.ID);
                await base.UpdateOneAsync(filter, t, isUpsert,WriteConcern.Acknowledged);
            }
            else
            {
                await base.InsertAsync(t,WriteConcern.Acknowledged);
            }
        }

        /// <summary>
        /// 查询记录条数
        /// </summary>
        /// <param name="filterExp"></param>
        /// <returns></returns>
        public async Task<long> CountAsync(Expression<Func<TEntity, bool>> filterExp)
        {
            return await base.CountAsync(filterExp: filterExp);
        }

        /// <summary>
        /// 根据条件修改数据
        /// </summary>
        /// <param name="filterExp"></param>
        /// <param name="update"></param>
        /// <returns></returns>
        public async Task<bool> FindOneAndUpdateAsync(Expression<Func<TEntity, bool>> filterExp, UpdateDefinition<TEntity> update)
        {
            return (await base.UpdateOneAsync(filterExp: filterExp, update: update)) != null;
        }

        public async Task<List<TEntity>> GetListAsync(Expression<Func<TEntity, bool>> filterExp)
        {
            return await base.GetListAsync(filterExp: filterExp);
        }

        public async Task InsertManyAsync(IEnumerable<TEntity> list)
        {
            await base.InsertBatchAsync(list);
        }

        public async Task UpdateManyAsync(IEnumerable<TEntity> list)
        {
            foreach (var item in list)
                await InsertOrUpdateAsync(item, false);
        }

        public async Task Remove(TEntity t)
        {
            var filter = Filter.Eq("ID", t.ID);
            await DeleteOneAsync(filter);
        }

        public async Task Remove(TKey id)
        {
            await DeleteOneAsync(id);
        }

        public Task<bool> Exists(TKey id)
        {
            var filter = Filter.Eq("ID", id);
            return ExistsAsync(filter);
        }
    }
}

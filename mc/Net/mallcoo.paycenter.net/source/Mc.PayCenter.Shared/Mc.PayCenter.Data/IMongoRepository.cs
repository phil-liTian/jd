using System.Threading.Tasks;
using Repository.IEntity;
using System.Collections.Generic;
using System.Linq.Expressions;
using System;
using MongoDB.Driver;

namespace Mc.PayCenter.Data
{
    public interface IMongoRepository<T,TKey> where T : class, IEntity<TKey>, new()
    {
        Task<bool> InsertAsync(T t);
        Task<T> GetAsync(TKey id, ReadPreference readPreference = null);
        Task  InsertOrUpdateAsync(T t, bool isUpsert = true);
        Task<List<T>> GetListAsync(Expression<Func<T, bool>> filterExp);
        Task<bool> FindOneAndUpdateAsync(Expression<Func<T, bool>> filterExp, UpdateDefinition<T> update);
        Task<long> CountAsync(Expression<Func<T, bool>> filterExp);
        Task InsertManyAsync(IEnumerable<T> list);
        Task UpdateManyAsync(IEnumerable<T> list);
        Task Remove(T t);
        Task Remove(TKey id);
        Task<bool> Exists(TKey id);
    }
}

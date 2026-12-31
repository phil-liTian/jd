using System.Collections.Generic;
using System.Threading.Tasks;
using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Util;
using MongoDB.Driver;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(ISpMallRepository))]
    public class SpMallRepository:SpMallBaseRepository<Mall.GeneralEntity.Mall,long>,ISpMallRepository
    {
        public async Task<string> GetSpMallName(long mallId)
        {
            var mall= await GetAsync(mallId, a=>new { a.Name});
            return mall?.Name;
        }

        public async Task<List<Mall.GeneralEntity.Mall>> GetMallsById(IEnumerable<long> ids)
        {
            var filter = Filter.In(nameof(Mall.GeneralEntity.Mall.ID), ids);
            var projection =
                Projection.Include(nameof(Mall.GeneralEntity.Mall.ID)).Include(nameof(Mall.GeneralEntity.Mall.Name));
            return await GetListAsync(filter, projection);
        }

        public async Task<string> GetSpMallTel(long mallId)
        {
            var mall = await GetAsync(mallId, a => new { a.Telphone });
            return mall?.Telphone;
        }
        public async Task<List<Mall.GeneralEntity.Mall>> GetAll()
        {
            var projection =
            Projection.Include(nameof(Mall.GeneralEntity.Mall.ID)).Include(nameof(Mall.GeneralEntity.Mall.Name));
            var mallList = await GetListAsync(null,projection);
            return mallList;
        }
    }
}

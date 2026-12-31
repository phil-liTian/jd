using System.Threading.Tasks;
using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository
{
    //[DependencyIoc(typeof(IPpMallRepository))]
    //public class PpMallRepository:PpMallBaseRepository<Mall.GeneralEntity.Mall,long>,IPpMallRepository
    //{
    //    public async Task<string> GetPpMallName(long mallId)
    //    {
    //        var mall = await GetAsync(mallId, a => new { a.Name});
    //        return mall?.Name;
    //    }
    //}
}

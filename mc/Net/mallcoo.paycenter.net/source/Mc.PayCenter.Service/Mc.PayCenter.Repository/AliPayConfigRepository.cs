using System.Collections.Generic;
using System.Threading.Tasks;
using Mc.Mall.GeneralEntity.Pay;
using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository
{
    //[DependencyIoc(typeof(IAliPayConfigRepository))]
    //public class AliPayConfigRepository:PpMallBaseRepository<AliPayConfig,long>,IAliPayConfigRepository
    //{
    //    public async Task<List<AliPayConfig>> GetListByMall(IEnumerable<long> mids, PayTarget target)
    //    {
    //        var filter = Filter.In(nameof(AliPayConfig.MallID), mids);
    //        filter = Filter.And(filter, Filter.In(nameof(AliPayConfig.PayTargetList), new List<long> { (long) target}));
    //        return await base.GetListAsync(filter);
    //    }
    //}
}

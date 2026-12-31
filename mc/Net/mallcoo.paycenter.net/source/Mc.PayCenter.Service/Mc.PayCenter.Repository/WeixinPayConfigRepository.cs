using System.Collections.Generic;
using System.Threading.Tasks;
using Mc.Mall.GeneralEntity.Pay;
using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository
{
    //[DependencyIoc(typeof(IWeixinPayConfigRepository))]
    //public class WeixinPayConfigRepository:PpMallBaseRepository<WeixinPayConfig,string>,IWeixinPayConfigRepository
    //{
    //    public async Task<List<WeixinPayConfig>> GetListByMall(IEnumerable<long> mids, PayTarget target)
    //    {
    //        var filter = Filter.In(nameof(WeixinPayConfig.MallID), mids);
    //        filter = Filter.And(filter, Filter.In(nameof(WeixinPayConfig.PayTargetList), new List<long> { (long)target }));
    //        return await base.GetListAsync(filter);
    //    }
    //}
}

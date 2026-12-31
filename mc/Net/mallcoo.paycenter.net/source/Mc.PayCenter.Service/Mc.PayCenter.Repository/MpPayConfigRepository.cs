using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Mc.Mall.GeneralEntity.Pay;
using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository
{
    //[DependencyIoc(typeof(IMpPayConfigRepository))]
    //public class MpPayConfigRepository:PpMallBaseRepository<MpPayConfig,String>,IMpPayConfigRepository
    //{
    //    public async Task<List<MpPayConfig>> GetListByMall(IEnumerable<long> mids, PayTarget target)
    //    {
    //        var filter = Filter.In(nameof(MpPayConfig.MallID), mids);
    //        filter = Filter.And(filter, Filter.In(nameof(MpPayConfig.PayTargetList), new List<long> { (long)target }));
    //        return await base.GetListAsync(filter);
    //    }
    //}
}

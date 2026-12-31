using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Mc.Mall.GeneralEntity.Pay;
using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository
{
    //[DependencyIoc(typeof(IPayTypeConfigRepository))]
    //public class PayTypeConfigRepository : PpMallBaseRepository<PayTypeConfig, String>, IPayTypeConfigRepository
    //{
    //    public async Task<List<PayTypeConfig>> GetUnImportConfig(IEnumerable<long> mallIds, PayTarget payTarget, int count, string lastId)
    //    {
    //        var filter = Filter.Nin(nameof(PayTypeConfig.MallID), mallIds);
    //        filter = Filter.And(filter, Filter.In("PayTargetPayTypeList.PayTarget", new List<int> { (int)payTarget }));
    //        if (!string.IsNullOrEmpty(lastId))
    //            filter = Filter.And(filter, Filter.Gt(nameof(PayTypeConfig.ID), lastId));
    //        //只取大于10000的商场
    //        filter = Filter.And(filter, Filter.Gt(nameof(PayTypeConfig.MallID), 10000));
    //        var sort = Sort.Ascending(nameof(PayTypeConfig.ID));
    //        return await base.GetListAsync(filter, null, sort, count);
    //    }
    //}
}

using System;
using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.SDK.WxPay.WxResult;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(IWxUnifiedResultRepository))]
    public class WxUnifiedResultRepository: PayCenterBaseRepository<UnifiedResult,String>,IWxUnifiedResultRepository
    {
        
    }
}

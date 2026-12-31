using System;
using Mc.PayCenter.SDK.WxPay.WxResult;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    public interface IWxUnifiedResultRepository:IMongoRepository<UnifiedResult,String>
    {
    }
}

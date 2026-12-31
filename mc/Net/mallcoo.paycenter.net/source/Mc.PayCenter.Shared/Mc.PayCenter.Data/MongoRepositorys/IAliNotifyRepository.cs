using System;
using Mc.PayCenter.SDK.AliPay.AliResult;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    public interface IAliNotifyRepository:IMongoRepository<AliNotify,String>
    {
    }
}

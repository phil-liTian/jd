using System;
using Mc.PayCenter.SDK.AliPay;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    public interface IAliPayParamRepository:IMongoRepository<AliPayParams,String>
    {
    }
}

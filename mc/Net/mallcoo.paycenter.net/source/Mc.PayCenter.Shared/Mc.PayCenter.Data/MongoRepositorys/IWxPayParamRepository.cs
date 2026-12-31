using System;
using Mc.PayCenter.SDK.WxPay.WxRequest;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    public interface IWxPayParamRepository:IMongoRepository<WxPayParams,String>
    {
    }
}

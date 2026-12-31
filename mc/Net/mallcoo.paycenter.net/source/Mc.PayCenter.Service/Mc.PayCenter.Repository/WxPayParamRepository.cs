using System;
using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.SDK.WxPay.WxRequest;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(IWxPayParamRepository))]
    public class WxPayParamRepository: PayCenterBaseRepository<WxPayParams,String>,IWxPayParamRepository
    {
    }
}

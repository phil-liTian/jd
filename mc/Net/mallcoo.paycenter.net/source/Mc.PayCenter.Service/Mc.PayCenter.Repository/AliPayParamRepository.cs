using System;
using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.SDK.AliPay;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(IAliPayParamRepository))]
    public class AliPayParamRepository: PayCenterBaseRepository<AliPayParams,String>,IAliPayParamRepository
    {
    }
}

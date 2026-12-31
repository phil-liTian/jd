using System;
using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.SDK.AliPay.AliResult;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(IAliNotifyRepository))]
    public class AliNotifyRepository: PayCenterBaseRepository<AliNotify,String>,IAliNotifyRepository
    {
    }
}

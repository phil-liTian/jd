using System;
using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.SDK.WxPay.WxResult;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(IWxNotifyRepository))]
    public class WxNotifyRepository: PayCenterBaseRepository<WechatNotify,String>,IWxNotifyRepository
    {
    }
}

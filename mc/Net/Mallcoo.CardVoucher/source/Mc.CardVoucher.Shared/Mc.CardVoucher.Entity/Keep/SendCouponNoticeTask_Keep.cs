using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Entity.Keep
{
    /// <summary>
    /// 领券成功发送通知任务 - 存档
    /// </summary>
    [BsonIgnoreExtraElements]
    public class SendCouponNoticeTask_Keep : SendCouponNoticeTask
    {

    }
}

using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Entity.Keep
{
    /// <summary>
    /// 券过期通知业务系统任务 - 留存
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CouponExpiredNoticeTask_Keep : CouponExpiredNoticeTask
    {

    }
}

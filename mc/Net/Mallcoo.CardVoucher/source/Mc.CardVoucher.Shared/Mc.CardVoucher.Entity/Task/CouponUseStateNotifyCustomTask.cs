using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Entity
{
    /// <summary>
    /// 定制的券状态变更通知任务表
    /// 用于及时处理特定通知（比如薛彦要求的功能：接收某个指定商场的所有停车券的发券mq，然后去调用第三方接口发券让用户车辆出场可用）
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CouponUseStateNotifyCustomTask : CouponUseStateNotifyTask
    {

    }
}

using Mc.CardVoucher.Entity.Keep;
using Mc.CardVoucher.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Repository.Keep
{
    /// <summary>
    /// 领券通知任务 - 留存 - 异步仓储
    /// </summary>
    public class SendCouponNoticeTask_KeepRepositoryAsync : Ext_CardVoucherBaseRepositoryAsync_Mongo<SendCouponNoticeTask_Keep, string>
    {
    }
}

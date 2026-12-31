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
    /// 券过期后通知相关业务系统任务 - 留存  - 异步仓储
    /// </summary>
    public class CouponExpiredNoticeTask_KeepRepositoryAsync : Ext_CardVoucherBaseRepositoryAsync_Mongo<CouponExpiredNoticeTask_Keep, string>
    {

    }
}

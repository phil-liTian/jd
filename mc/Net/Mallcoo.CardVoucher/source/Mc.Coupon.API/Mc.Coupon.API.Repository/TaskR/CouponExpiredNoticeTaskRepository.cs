using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.Repository.TaskR
{
    /// <summary>
    /// 卡券 状态变更通知任务 - 异步仓储
    /// </summary>
    public class CouponExpiredNoticeTaskRepositoryAsync : Ext_CardVoucherBaseRepositoryAsync_Mongo<CouponExpiredNoticeTask, string>
    {
        
    }
}

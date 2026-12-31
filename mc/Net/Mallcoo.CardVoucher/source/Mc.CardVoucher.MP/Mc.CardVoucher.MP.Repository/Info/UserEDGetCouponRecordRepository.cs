using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Repository.Info
{
    /// <summary>
    /// 每人每日领取记录 - 异步仓储
    /// </summary>
    public class UserEDGetCouponRecordRepository : Ext_CardVoucherBaseRepositoryAsync_Mongo<UserEDGetCouponRecord, string>
    {
        
    }
}

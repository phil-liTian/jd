using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.Repository
{
    /// <summary>
    /// 券追踪-异步仓储
    /// </summary>
    [Obsolete("彻底废弃", true)]
    public class CouponTrackRepositoryAsync : Ext_CardVoucherBaseRepositoryAsync_Mongo<CouponTrack, string>
    {

    }
}

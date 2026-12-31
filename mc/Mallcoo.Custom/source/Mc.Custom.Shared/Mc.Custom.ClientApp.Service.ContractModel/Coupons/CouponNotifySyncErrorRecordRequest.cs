using Mc.Custom.Enum.Coupon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Coupons
{
    /// <summary>
    /// 券通知同步异常记录查询
    /// </summary>
    public class CouponNotifySyncErrorRecordRequest : PageRequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
    }

    public class CouponNotifySyncCompleteRequest : BaseRequest
    {
        /// <summary>
        /// 券码
        /// </summary>
        public string VCode { get; set; }
        /// <summary>
        /// 券通知类型
        /// </summary>
        public CouponNotifyType NotifyType { get; set; }
    }
    public class CouponNotifySyncCompleteManyRequest<TEntity> : BaseRequest
        where TEntity : CouponNotifySyncCompleteModel
    {
        public long MallID { get; set; }
        /// <summary>
        /// 总条数
        /// </summary>
        public int Count { get; set; }
        /// <summary>
        /// 传入集合
        /// </summary>
        public List<TEntity> Items { get; set; }
    }

    public class CouponNotifySyncCompleteModel
    {
        /// <summary>
        /// 券码
        /// </summary>
        public string VCode { get; set; }
    }
    public class BasicCouponNotifySyncCompleteModel : CouponNotifySyncCompleteModel
    {
        /// <summary>
        /// 券通知类型
        /// </summary>
        public CouponNotifyType NotifyType { get; set; }
    }
}

using Mc.Custom.Enum.Coupon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Coupons
{
    public class CouponNotifySyncErrorRecordResponse<TEntity> : PageResponseModel<List<TEntity>> where TEntity : BaseCouponNotifySyncErrorRecordResponseModel
    {

    }

    public class BaseCouponNotifySyncErrorRecordResponseModel
    {
        /// <summary>
        /// 券码 - 发券时仅第三方券码有
        /// </summary>
        public string VCode { get; set; }
    }

    public class CouponNotifySyncErrorRecordResponseModel : BaseCouponNotifySyncErrorRecordResponseModel
    {
        /// <summary>
        /// 通知类型 发券、核销、过期、作废
        /// </summary>
        public CouponNotifyType NotifyType { get; set; }
    }
}

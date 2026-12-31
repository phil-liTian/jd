using Mc.Custom.ClientApp.Service.ContractModel.Coupons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.TGL
{
    public class TGLCouponNotifySyncErrorRecordResponse : CouponNotifySyncErrorRecordResponse<TGLCouponNotifySyncErrorRecordResponseModel>
    {
    }

    public class TGLCouponNotifySyncErrorRecordResponseModel : BaseCouponNotifySyncErrorRecordResponseModel
    {
        /// <summary>
        /// 1.核销，2.过期，3.作废
        /// </summary>
        public int CouponStatus { get; set; }
    }
}

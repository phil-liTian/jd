using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon
{
    /// <summary>
    /// 要核销的券信息【参数】
    /// </summary>
    public class CouponInfo_CancelVerifiParam
    {
        /// <summary>
        /// 商场ID【必填】
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商家(商家帐号登录时传入)
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 用户ID（撤销核销必传，撤销核销check接口可以不传）
        /// </summary>
        [Obsolete("废弃，撤销核销和撤销核销Check时不必传入")]
        public long UserID { get; set; }

        /// <summary>
        /// 券码【必填】
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 撤销原因类型（撤销核销check接口可以不传）
        /// </summary>
        public List<CancelType> CancelTypeList { get; set; }

        /// <summary>
        /// 撤销核销原因描述（撤销核销check接口可以不传）
        /// </summary>
        public string CancelDesc { get; set; }

        /// <summary>
        /// 构造
        /// </summary>
        public CouponInfo_CancelVerifiParam()
        {
            CancelTypeList = new List<CancelType>();
        }
    }
}

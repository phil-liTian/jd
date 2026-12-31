using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon
{
    /// <summary>
    /// [口令核销接口]参数
    /// </summary>
    public class PasswordUseParam : BaseParam
    {
        /// <summary>
        /// 商场ID【必填】
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名称【必填】
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 核销口令【必填】
        /// </summary>
        public string Password { get; set; }

        /// <summary>
        /// 用户ID【必填】
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 券码【必填】
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 变更渠道【必填】
        /// </summary>
        public CouponChangeChannelV2 ChangeChannel { get; set; }

        /// <summary>
        /// 变更平台【必填】
        /// </summary>
        public CouponChangePlatformV2 ChangePlatform { get; set; }
    }
}

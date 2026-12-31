using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon
{
    /// <summary>
    /// 券撤销核销 入参
    /// </summary>
    public class CancelVerifiParam : BaseParam
    {
        /// <summary>
        /// 待撤销券集合[必填]
        /// </summary>
        public List<CouponInfo_CancelVerifiParam> CouponInfoList { get; set; }

        /// <summary>
        /// 是否使用配置信息(内部部分接口需要撤销核销，不应用商场配置)默认false 不使用商场配置
        /// </summary>
        public bool IsAllowCouponConfig { get; set; }

        /// <summary>
        /// 变更渠道[必填]
        /// </summary>
        public CouponChangeChannelV2 ChangeChannel { get; set; }

        /// <summary>
        /// 变更人ID[必填]
        /// </summary>
        public long ChangePeopleID { get; set; }

        /// <summary>
        /// 变更人[必填]
        /// </summary>
        public string ChangePeople { get; set; }

        /// <summary>
        /// 变更平台[必填]
        /// </summary>
        public CouponChangePlatformV2 ChangePlatform { get; set; }
    }
}

using Mc.Coupon.Weixin.Entity.WX;
using Mc.Coupon.Weixin.Enum.ConponCenter;
using System;
using System.Collections.Generic;

namespace Mc.Coupon.Weixin.WebApi.ContractModel.V1.Coupon
{
    /// <summary>
    /// 获取券明细信息 内部回参
    /// </summary>
    public class InnerCouponDetailModel
    {
        /// <summary>
        /// 卡券类型
        /// </summary>
        public CardVoucherType? Type { get; set; }

        /// <summary>
        /// 卡券名称
        /// </summary>
        public string Name { get; set; }
       

        #region 核销相关信息

        /// <summary>
        /// 核销方（1:不用核销 2：商场 3：商家）
        /// </summary>
        public VerificationType? Verification { get; set; }
        
        #endregion

        /// <summary>
        /// 删除时间
        /// </summary>
        public DateTime? DelTime { get; set; }

        /// <summary>
        /// 启用时间
        /// </summary>
        public DateTime? EnableTime { get; set; }

        /// <summary>
        /// 过期时间
        /// </summary>
        public DateTime? OverdueTime { get; set; }

        /// <summary>
        /// 使用状态（单券状态）
        /// </summary>
        public UseCouponState? UseState { get; set; }

        /// <summary>
        /// 批次编号
        /// </summary>
        public string BatchNO { get; set; }
        /// <summary>
        /// 核销商户版本号
        /// </summary>
        public long VerifiRuleVersionID { get; set; }
        /// <summary>
        /// 券附属规则信息
        /// </summary>
        public InnerCouponAffiliate_Out InnerCouponAffiliate { get; set; }

    }
}

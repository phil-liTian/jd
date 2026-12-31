using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon
{
    /// <summary>
    /// 根据事务ID集合获取对应的卡券集合 实体
    /// </summary>
    public class GetCouponListByBusinessIDs_Out
    {
        /// <summary>
        /// 券ID
        /// </summary>
        [Obsolete("废弃，改成使用CouponID")]
        public long CVIID { get; set; }

        /// <summary>
        /// 券模板ID
        /// </summary>
        public long CouponRuleID { get; set; }

        /// <summary>
        /// 券ID
        /// </summary>
        public long CouponID { get; set; }

        /// <summary>
        /// 券名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 券码
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 券类型
        /// </summary>
        public CardVoucher.Enum.CardVoucherType Type { get; set; }

        /// <summary>
        /// 使用状态（单券状态）
        /// </summary>
        public CardVoucher.Enum.UseCouponState UseState { get; set; }

        /// <summary>
        /// 卡券状态
        /// </summary>
        public CardVoucher.Enum.State State { get; set; }

        /// <summary>
        /// 券码展示类型（二维码、条形码、……）
        /// </summary>
        public CardVoucher.Enum.CouponShowType ShowType { get; set; }

        /// <summary>
        /// 卡券展示码（相对地址，需要自己加上 “m-t.mallcoo.cn/a/home/service/”（示例） 拼接后使用）
        /// </summary>
        public string CodeUrl { get; set; }

        /// <summary>
        /// 券有效期描述
        /// </summary>
        public string ValidityPeriodDesc { get; set; }
    }
}

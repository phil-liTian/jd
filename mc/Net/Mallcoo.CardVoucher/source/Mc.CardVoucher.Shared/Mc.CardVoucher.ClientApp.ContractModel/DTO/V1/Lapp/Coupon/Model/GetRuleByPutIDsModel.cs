using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ClientApp.ContractModel.DTO.V1.Lapp.Coupon
{
    /// <summary>
    /// 获取投放的券规则基本信息列表 出参
    /// </summary>
    public class GetRuleByPutIDsModel
    {
        /// <summary>
        /// 券规则ID
        /// </summary>
        public long CouponRuleID { get; set; }

        /// <summary>
        /// 投放ID
        /// </summary>
        public long PICMID { get; set; }

        /// <summary>
        /// 券名称(标题)
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 副标题
        /// </summary>
        public string Subtitle { get; set; }

        /// <summary>
        /// 卡券类型
        /// </summary>
        public CardVoucherType Type { get; set; }

        /// <summary>
        /// 卡券类型描述
        /// </summary>
        public string TypeDesc { get; set; }

        /// <summary>
        /// 券有效期描述
        /// </summary>
        public string ValidityPeriod { get; set; }

        /// <summary>
        /// 券Logo集合
        /// </summary>
        public List<string> LogoList { get; set; }

        /// <summary>
        /// 参与商家集合（核销商户）
        /// </summary>
        public List<JoinShop> JoinShopList { get; set; }
    }
}

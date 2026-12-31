using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel.DTO.Lapp
{
    /// <summary>
    /// 券详细信息【C端】
    /// </summary>
    public class CouponInfoBuyModel
    {
        /// <summary>
        /// 券ID
        /// </summary>
        public long CardVoucherInfoID { get; set; }

        /// <summary>
        /// 券名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 卡券类型名称
        /// </summary>
        public CardVoucherType Type { get; set; }

        /// <summary>
        /// 有效期
        /// </summary>
        public string expDate { get; set; }

        /// <summary>
        /// 使用状态（单券状态）
        /// </summary>
        public UseCouponState UseState { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public State State { get; set; }

    }


}

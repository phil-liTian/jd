using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1
{
    /// <summary>
    /// 发券，单张券的发券详情
    /// </summary>
    public class SendCouponItemDetailEntity
    {
        /// <summary>
        /// 券名称
        /// </summary>
        public string CVRName { get; set; }

        /// <summary>
        /// 卡券类型
        /// </summary>
        public CardVoucherType Type { get; set; }

        /// <summary>
        /// 券有效期描述
        /// </summary>
        public string TermOfValidity { get; set; }

        /// <summary>
        /// 发券张数
        /// </summary>
        public int TotalCount { get; set; }

        /// <summary>
        /// 副标题
        /// </summary>
        public string SubTitle { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 描述对应ID1：已过期  2：已发完  3：领取成功  4：重复领取  5：已被领完
        /// </summary>
        public int DescID { get; set; }

        /// <summary>
        /// 券Logo集合
        /// </summary>
        public List<string> LogoList { get; set; }
    }
}

using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon
{
    /// <summary>
    /// 查询当前用户当前时间点可以使用的优惠券列表
    /// </summary>
    public class QueryCurrentCouponParam : BaseParam
    {
        /// <summary>
        /// 卡券模板ID
        /// </summary>
        public long CardVoucherRuleID { get; set; }

        /// <summary>
        /// 卡券类型
        /// </summary>
        public CardVoucherType Type { get; set; }

        /// <summary>
        /// 平台类型（领取平台）
        /// </summary>
        public OPType OPType { get; set; }

        /// <summary>
        /// 渠道ID
        /// </summary>
        public long PutInChannelID { get; set; }

        /// <summary>
        /// 商场ID【必填】
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID【必填】
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 核销方（1:不用核销 2：商场 3：商家）
        /// </summary>
        public VerificationType Verification { get; set; }

        /// <summary>
        /// 每页数量【必填】
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// 页码【必填】
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public QueryCurrentCouponParam()
        {
            PageSize = 10;
            PageIndex = 1;
        }
    }
}

using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon
{
    /// <summary>
    /// 通过发券ID查询券模板信息 返回值
    /// </summary>
    public class GetCardVoucherRuleBySCIIDModel
    {
        /// <summary>
        /// 卡券模板ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 投放券模板ID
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
        /// 类型
        /// </summary>
        public CardVoucherType Type { get; set; }

        /// <summary>
        /// 类型简称
        /// </summary>
        public string TypeName { get; set; }

        /// <summary>
        /// 简介
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 使用时段
        /// </summary>
        public string PartTime { get; set; }

        /// <summary>
        /// 客服电话
        /// </summary>
        public string ConsumerHotline { get; set; }

        /// <summary>
        /// 使用须知
        /// </summary>
        public string UseDesc { get; set; }

        /// <summary>
        /// 核销方（1:不用核销 2：商场 3：商家）
        /// </summary>
        public VerificationType Verification { get; set; }

        /// <summary>
        /// 有效期描述
        /// </summary>
        public string ValidityPeriod { get; set; }
    }
}

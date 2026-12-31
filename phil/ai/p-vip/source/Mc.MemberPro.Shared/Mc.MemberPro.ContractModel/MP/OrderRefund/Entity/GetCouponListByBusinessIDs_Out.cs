using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ContractModel.MP.OrderRefund
{
    /// <summary>
    /// 根据事务ID集合获取对应的卡券集合 实体【付费会员自建内部使用】
    /// </summary>
    public class GetCouponListByBusinessIDs_Out
    {
        /// <summary>
        /// 三级渠道ID
        /// </summary>
        public string BusinessID { get; set; }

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
        public int Type { get; set; }

        /// <summary>
        /// 使用状态（单券状态）
        /// </summary>
        public int UseState { get; set; }

        /// <summary>
        /// 卡券状态
        /// </summary>
        public int State { get; set; }

        /// <summary>
        /// 券有效期描述
        /// </summary>
        public string ValidityPeriodDesc { get; set; }

        /// <summary>
        /// 启用时间
        /// </summary>
        public DateTime EnableTime { get; set; }

        /// <summary>
        /// 过期时间
        /// </summary>
        public DateTime OverdueTime { get; set; }
    }
}

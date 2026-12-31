using Mc.Incentive.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Entity
{
    /// <summary>
    /// 参与的券规则
    /// </summary>
    [BsonIgnoreExtraElements]
    public class JoinCoupon
    {
        /// <summary>
        /// 唯一值
        /// </summary>
        public string GUID { get; set; }
        /// <summary>
        /// 券规则ID(Coupon.CardVoucherRule._id)
        /// </summary>
        public long CVRID { get; set; }

        /// <summary>
        /// 券规则名称(Coupon.CardVoucherRule.Name)
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 投放ID(Coupon.PutInCouponManage._id)
        /// </summary>
        public long PICMID { get; set; }

        /// <summary>
        /// 卡券类型（Coupon.CardVoucherRule.Type）
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// 每次发放数量
        /// </summary>
        public int SendCount { get; set; }

        /// <summary>
        /// 之前发放量（仅计算使用）
        /// </summary>
        public int BeforSendCount { get; set; }
    }
}

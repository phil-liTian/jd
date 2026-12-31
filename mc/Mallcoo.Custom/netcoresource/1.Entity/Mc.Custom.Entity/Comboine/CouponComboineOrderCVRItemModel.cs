using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Coupons.Comboine
{
    /// <summary>
    /// 券组合消费订单 - 券详情
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CouponComboineOrderCVRItemModel
    {
        /// <summary>
        /// 券规则编号
        /// </summary>
        public string CouponRuleNo { get; set; }
        /// <summary>
        /// 券名称
        /// </summary>
        public string Name { get; set; } 
        /// <summary>
        /// 券码
        /// </summary>
        public string VCode { get; set; }
        /// <summary>
        /// 优惠金额
        /// </summary>
        public decimal ReduceMoney { get; set; }
    }
}

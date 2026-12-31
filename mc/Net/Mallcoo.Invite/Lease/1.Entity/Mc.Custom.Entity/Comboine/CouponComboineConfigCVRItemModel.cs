using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Coupons.Comboine
{
    /// <summary>
    /// 券组合配置 - 券详情
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CouponComboineConfigCVRItemModel
    {
        /// <summary>
        /// 券规则Id
        /// </summary>
        public long CVRId { get; set; }
        /// <summary>
        /// 券规则编号
        /// </summary>
        public string CVRNo { get; set; }
        /// <summary>
        /// 券名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 优惠信息
        /// </summary>
        public decimal ReduceMoney { get; set; }
        /// <summary>
        /// 抵扣条件
        /// </summary>
        public decimal Deductible { get; set; }
        /// <summary>
        /// 最多使用张数
        /// </summary>
        public int NumLimit { get; set; }
    }
}

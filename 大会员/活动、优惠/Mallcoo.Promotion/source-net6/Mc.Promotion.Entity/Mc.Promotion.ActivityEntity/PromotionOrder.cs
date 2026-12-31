using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.ActivityEntity
{
    /// <summary>
    /// 订单
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class PromotionOrder : Mc.Mall.Entity.PromotionOrder
    {
        /// <summary>
        /// 场次日期--2025-12-23 存储为20251223
        /// </summary>
        public int SessionDay { get; set; }
    }
}

using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.ActivityEntity
{
    /// <summary>
    /// 活动优惠分类
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class PromotionCategory : Mc.Mall.Entity.PromotionCategory
    {
        /// <summary>
        /// 活动筛选项标签开关
        /// </summary>
        public bool IsOpenActFilterTag { get; set; } = false;

        /// <summary>
        /// 是否开启滑块验证
        /// </summary>
        public bool IsEnableSliderVerification { get; set; } = false;
    }
}

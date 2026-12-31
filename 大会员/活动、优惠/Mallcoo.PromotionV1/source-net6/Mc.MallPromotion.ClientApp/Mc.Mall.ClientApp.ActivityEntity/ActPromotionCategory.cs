using MongoDB.Bson.Serialization.Attributes;
using System;

namespace Mc.Mall.ClientApp.ActivityEntity
{
    /// <summary>
    /// 活动分类实体（继承自 Mc.Mall.Entity.PromotionCategory，扩展字段）
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class PromotionCategory : Mc.Mall.Entity.PromotionCategory
    {
        /// <summary>
        /// 是否开启活动筛选项标签（默认 false）
        /// </summary>
        public bool IsOpenActFilterTag { get; set; } = false;

        /// <summary>
        /// 是否开启滑块验证码（默认 false）
        /// </summary>
        public bool IsEnableSliderVerification { get; set; } = false;
    }
}

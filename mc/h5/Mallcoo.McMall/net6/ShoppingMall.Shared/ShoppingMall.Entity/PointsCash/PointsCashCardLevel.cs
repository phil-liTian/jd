using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.PointsCash
{
    /// <summary>
    /// 卡等级兑换比例配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class PointsCashCardLevel
    {
        /// <summary>
        /// 获取或设置一个值，该值指示会员是否为付费会员。
        /// </summary>
        public bool IsPlus { get; set; }

        /// <summary>
        /// 获取或设置会员卡等级。
        /// </summary>
        public string CardLevelID { get; set; }

        /// <summary>
        /// 获取或设置积分金额比例（金额）。
        /// </summary>
        public decimal RateMoney { get; set; }

        /// <summary>
        /// 获取或设置积分金额比例（积分）。
        /// </summary>
        public decimal RatePoints { get; set; }
    }
}

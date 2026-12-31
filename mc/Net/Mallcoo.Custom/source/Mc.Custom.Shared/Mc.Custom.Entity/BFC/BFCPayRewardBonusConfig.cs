using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.BFC
{
    /// <summary>
    /// BFC线上支付送积分配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class BFCPayRewardBonusConfig : LBaseMPEntity
    {
        /// <summary>
        /// 商场核销时使用的商户ID
        /// </summary>
        public long ShopId { get; set; }
        /// <summary>
        /// 活动
        /// </summary>
        public bool IsActivity { get; set; }
        /// <summary>
        /// 团购
        /// </summary>
        public bool IsTuan { get; set; }
        /// <summary>
        /// 积分换礼
        /// </summary>
        public bool IsGift { get; set; }
        /// <summary>
        /// 车场缴费
        /// </summary>
        public bool IsParkPay { get; set; }
    }
}

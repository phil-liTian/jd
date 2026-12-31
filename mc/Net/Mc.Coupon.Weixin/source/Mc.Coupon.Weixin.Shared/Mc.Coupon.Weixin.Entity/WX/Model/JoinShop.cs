using MongoDB.Bson.Serialization.Attributes;

namespace Mc.Coupon.Weixin.Entity.WX
{
    /// <summary>
    /// 核销商家
    /// </summary>
    [BsonIgnoreExtraElements]
    public class JoinShop
    {
        /// <summary>
        /// 商场ID（商家对应的商场ID）
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        ///商家ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        ///商家名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        ///商家Logo
        /// </summary>
        public string Logo { get; set; }
    }
}

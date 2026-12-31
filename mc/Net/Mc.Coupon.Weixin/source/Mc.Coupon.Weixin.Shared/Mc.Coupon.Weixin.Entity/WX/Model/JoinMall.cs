using MongoDB.Bson.Serialization.Attributes;

namespace Mc.Coupon.Weixin.Entity.WX
{
    /// <summary>
    /// 适用商场
    /// </summary>
    [BsonIgnoreExtraElements]
    public class JoinMall
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        ///商场名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        ///商场Logo
        /// </summary>
        public string Logo { get; set; }
    }
}
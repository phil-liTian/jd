using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum.Custom;

namespace ShoppingMall.Entity.Custom
{
    /// <summary>
    /// 商品定制 尺寸信息
    /// </summary>
    [BsonIgnoreExtraElements]
    public class SizeAttribute
    {
        /// <summary>
        /// 尺寸类型
        /// </summary>
        public SizeTypeEnum Type { get; set; }

        /// <summary>
        /// 高 /mm
        /// </summary>
        public string Height { get; set; }

        /// <summary>
        /// 宽 /mm
        /// </summary>
        public string Width { get; set; }

        /// <summary>
        /// 距离顶部距离 /mm
        /// </summary>
        public string Top { get; set; }

        /// <summary>
        /// 左边缘与酒瓶左侧距离 /mm
        /// </summary>
        public string Left { get; set; }
    }
}
using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum.Custom;

namespace ShoppingMall.Entity.Custom
{
    /// <summary>
    /// 定制商品  字体与颜色
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ColorAttribute
    {
        /// <summary>
        /// 类型
        /// </summary>
        public ColorTypeEnum Type { get; set; }

        /// <summary>
        /// 大小
        /// </summary>
        public string Size { get; set; }

        /// <summary>
        /// 字体
        /// </summary>
        public string Font { get; set; }

        /// <summary>
        /// 字数限制
        /// </summary>
        public int Limit { get; set; }

        /// <summary>
        /// 颜色
        /// </summary>
        public string Color { get; set; }

    }
}
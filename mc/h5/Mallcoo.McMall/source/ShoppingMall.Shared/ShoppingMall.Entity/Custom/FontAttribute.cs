using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom
{
    /// <summary>
    /// 订单字体 颜色配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class FontAttribute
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
        /// 字数限制
        /// </summary>
        public int Limit { get; set; }

        /// <summary>
        /// 颜色
        /// </summary>
        public string Color { get; set; }

        /// <summary>
        /// 字体
        /// </summary>
        public string Typeface { get; set; }

        /// <summary>
        /// 文字水平位置
        /// </summary>
        public string TextAlign { get; set; }

        /// <summary>
        /// 文字垂直位置
        /// </summary>
        public string VerticalAlign { get; set; }
    }
}

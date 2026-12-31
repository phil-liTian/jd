using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 商品精选分类的内容类型
    /// </summary>
    public enum ContentType
    {
        /// <summary>
        ///商品|1
        /// </summary>
        Item = 1,

        /// <summary>
        ///品牌|2
        /// </summary>
        Brand = 2
    }

    /// <summary>
    /// 精选 - 商品 -类型
    /// </summary>
    public enum ItemType
    {
        /// <summary>
        /// 商品
        /// </summary>
        Product=1,

        /// <summary>
        /// 广告位展示
        /// </summary>
        AdShow=2
    }
}

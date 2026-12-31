using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum.Custom
{
    /// <summary>
    ///定制相关图片类型
    /// </summary>
    public enum CustomPhotoType
    {
        /// <summary>
        /// 订单寄语主题合成图片
        /// </summary>
        [Description("订单寄语主题")]
        Order_WishTitle=1,

        /// <summary>
        /// 订单寄语内容合成图片
        /// </summary>
        [Description("订单寄语内容")]
        Order_WishContent =2,

        /// <summary>
        /// 购物车寄语主题 合成图片
        /// </summary>
        [Description("购物车寄语主题")]
        Cart_WishTitle =10,

        /// <summary>
        /// 购物车寄语内容 合成图片
        /// </summary>
        [Description("购物车寄语内容")]
        Cart_WishContent =11,

        /// <summary>
        /// 酒窖寄存寄语主题
        /// </summary>
        [Description("酒窖寄送寄语主题")]
        Delivery_WishTitle =20,

        /// <summary>
        /// 酒窖寄存寄语内容
        /// </summary>
        [Description("酒窖寄送寄语内容")]
        Delivery_WishContent = 21,

        /// <summary>
        /// 酒窖单寄语主题
        /// </summary>
        [Description("酒窖寄语主题")]
        Cellar_WishTitle = 30,

        /// <summary>
        /// 酒窖单寄语内容
        /// </summary>
        [Description("酒窖寄语内容")]
        Cellar_WishContent = 31,


        /// <summary>
        /// 酒窖单寄语主题
        /// </summary>
        [Description("转赠寄语主题")]
        Gift_WishTitle = 40,

        /// <summary>
        /// 酒窖单寄语内容
        /// </summary>
        [Description("转赠寄语内容")]
        Gift_WishContent = 41,
    }
}

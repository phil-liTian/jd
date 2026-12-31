using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 图片类型
    /// </summary>
    public enum PhotoType
    {
        /// <summary>
        /// 商品图片
        /// </summary>
        ProductPhoto = 1,

        /// <summary>
        /// 评论图片
        /// </summary>
        CommentPhoto = 2,

        /// <summary>
        /// 退款申请图片
        /// </summary>
        ApplyRefundPhoto = 3,

        /// <summary>
        /// 商品分享图片
        /// </summary>
        ProductSharePhoto=4,

        /// <summary>
        /// 商品标签
        /// </summary>
        ProductLabel=5,
    }
}

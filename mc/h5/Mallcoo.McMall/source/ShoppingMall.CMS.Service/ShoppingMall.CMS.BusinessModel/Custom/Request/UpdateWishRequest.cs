using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Request
{
    /// <summary>
    /// 更新寄语内容
    /// </summary>
    public class UpdateWishRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 订单号
        /// </summary>

        public string OrderNo { get; set; }

        /// <summary>
        /// 类型 1 私定人姓名  2 寄语内容
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// 寄语内容
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// 字体
        /// </summary>
        public string Font { get; set; }

        /// <summary>
        /// 字体大小
        /// </summary>
        public string FontSize { get; set; }
    }
}

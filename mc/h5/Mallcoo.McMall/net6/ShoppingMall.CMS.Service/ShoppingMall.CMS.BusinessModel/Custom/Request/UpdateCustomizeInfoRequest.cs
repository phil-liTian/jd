using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Request
{
    /// <summary>
    /// 修改定制信息接口 入参
    /// </summary>
    public class UpdateCustomizeInfoRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 定制订单ID
        /// </summary>
        public long COrderID { get; set; }

        /// <summary>
        /// 定制订单明细ID
        /// </summary>
        public long COrderDetailID { get; set; }

        /// <summary>
        /// 酒标Id
        /// </summary>
        public long WineLabelID { get; set; }

        /// <summary>
        /// 酒标背景Id
        /// </summary>
        public long WineLabelBackID { get; set; }

        /// <summary>
        /// 定制文字标题
        /// </summary>
        public string WishTitle { get; set; }

        //字体暂不支持修改
        ///// <summary>
        ///// 定制文字标题 字体
        ///// </summary>
        //public string WTFont { get; set; }

        /// <summary>
        /// 定制文字 寄语文案
        /// </summary>
        public string WishContent { get; set; }

        ///// <summary>
        ///// 定制文字寄语文案字体
        ///// </summary>
        //public string WCFont { get; set; }

        ///// <summary>
        ///// 定制文字寄语文案字体大小
        ///// </summary>
        //public string WCFontSize { get; set; }


        /// <summary>
        /// 寄语主题 合成图
        /// </summary>
        public string TitleImg { get; set; }

        /// <summary>
        /// 寄语内容 合成图
        /// </summary>
        public string ContentImg { get; set; }
    }
}

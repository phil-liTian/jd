using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Request
{
    /// <summary>
    /// 保存定制临时数据
    /// </summary>
    public class CustomTempDataRequest
    {

        /// <summary>
        /// 主键ID
        /// </summary>
        public string ID { get; set; }


        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 酒标Id
        /// </summary>
        public long WineLabelId { get; set; }

        /// <summary>
        /// 酒标背景Id
        /// </summary>
        public long WineLabelBackId { get; set; }


        /// <summary>
        /// 寄语配置Id
        /// </summary>
        public long WineWishId { get; set; }

        /// <summary>
        /// 定制文字标题
        /// </summary>
        public string WishTitle { get; set; }

        /// <summary>
        /// 定制文字标题 字体
        /// </summary>
        public string WTFont { get; set; }

        /// <summary>
        /// 定制文字 寄语文案
        /// </summary>
        public string WishContent { get; set; }

        /// <summary>
        /// 定制文字寄语文案字体
        /// </summary>
        public string WCFont { get; set; }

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

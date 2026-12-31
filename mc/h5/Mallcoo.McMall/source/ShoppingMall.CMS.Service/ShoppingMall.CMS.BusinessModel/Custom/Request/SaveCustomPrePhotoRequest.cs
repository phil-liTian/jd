using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Request
{
    /// <summary>
    /// 保存酒瓶、酒标与酒标背景合成缩略图
    /// </summary>
    public class SaveCustomPrePhotoRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 定制活动ID
        /// </summary>
        public long ActID { get; set; }

        /// <summary>
        /// 酒标ID
        /// </summary>
        public long WineLabelID { get; set; }
     
        /// <summary>
        /// 酒标背景ID
        /// </summary>
        public long WineLabelBackID { get; set; }


        /// <summary>
        /// 合成图片
        /// </summary>
        public string WineUrl { get; set; }

        /// <summary>
        /// 类型 1 效果图1  2 效果图2
        /// </summary>
        public int Type { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Dto
{
    /// <summary>
    /// 获取酒瓶、酒标与酒标背景合成缩略图 返回对象
    /// </summary>
    public class GetCustomPrePhotoDto
    {
        /// <summary>
        /// 酒标ID
        /// </summary>
        public long WineLabelID { get; set; }

        /// <summary>
        /// 酒标名称
        /// </summary>
        public string WineLabel { get; set; }

        /// <summary>
        /// 酒标 logo
        /// </summary>
        public string WineLabelUrl { get; set; }

        /// <summary>
        /// 酒标背景ID
        /// </summary>
        public long WineLabelBackID { get; set; }


        /// <summary>
        /// 酒标背景名称
        /// </summary>
        public string WineLabelBack { get; set; }

        /// <summary>
        ///酒标背景 logo
        /// </summary>
        public string WineLabelBackUrl { get; set; }

        /// <summary>
        /// 合成图片
        /// </summary>
        public string WineUrl { get; set; }
        /// <summary>
        /// 合成图片
        /// </summary>
        public string WineSpecUrl { get; set; }
    }
}

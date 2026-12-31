using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.BatchCustom.Dto
{
    /// <summary>
    /// 获取酒标相关信息
    /// </summary>
    public class GetWineLabelDto
    {
        /// <summary>
        /// 酒标
        /// </summary>
        public Dictionary<string, string> WineLabelList { get; set; }

        /// <summary>
        /// 酒标背景
        /// </summary>
        public Dictionary<string, string> WineLabelBackList { get; set; }
    }

}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Request
{
    /// <summary>
    /// 获取主题绑定酒标
    /// </summary>
    public class GetLabelConfigRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 主题配置ID
        /// </summary>
        public long TitleConfigID { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Request
{
    /// <summary>
    /// 获取主题模板
    /// </summary>
    public class GetTitleTempleRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 主题ID
        /// </summary>
        public long TitleID { get; set; }

        /// <summary>
        /// 主题配置ID
        /// </summary>
        public long TempID { get; set; }
    }
}

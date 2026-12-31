using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Request
{
    /// <summary>
    /// 获取公共酒标/徽标列表入参
    /// </summary>
    public class PubLabelGetListRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 定制类型 3| 徽标 4|酒标
        /// </summary>
        public CustomConfigType Type { get; set; }

        /// <summary>
        /// 第几页
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 每页大小
        /// </summary>
        public int PageSize { get; set; }

        public PubLabelGetListRequest()
        {
            PageIndex = 1;
            PageSize = 10;
        }
    }
}

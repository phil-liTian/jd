using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Request
{
    /// <summary>
    /// 获取定制商品活动列表
    /// </summary>
    public class GetCustomActListRequest: PageBase
    {
        /// <summary>
        /// 商品Id
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 活动状态
        /// </summary>
        public bool? IsOnline { get; set; }

        public GetCustomActListRequest() { 
        
        }
    }
}

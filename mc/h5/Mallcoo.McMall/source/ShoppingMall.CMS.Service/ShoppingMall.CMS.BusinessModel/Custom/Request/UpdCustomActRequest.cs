using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Request
{
    /// <summary>
    /// 活动状态更新入参
    /// </summary>
    public class UpdCustomActRequest
    {
        public long MallID { get; set; }
        /// <summary>
        /// 活动Id
        /// </summary>
        public long ActID { get; set; }
    }
}

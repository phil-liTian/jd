using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Request
{
    /// <summary>
    /// 获取定制单详情
    /// </summary>
    public class GetCOrderDetailRequest
    {
        public long MallID { get; set; }

        /// <summary>
        /// 定制单id
        /// </summary>
        public long COrderID { get; set; }
    }
}

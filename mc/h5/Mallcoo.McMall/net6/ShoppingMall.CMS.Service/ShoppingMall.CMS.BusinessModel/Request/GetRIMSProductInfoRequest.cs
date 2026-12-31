using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Request
{
    /// <summary>
    /// 获取昂捷商品信息
    /// </summary>
    public class GetRIMSProductInfoRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 昂捷商品Code
        /// </summary>
        public  string Code { get;set; }
             
    }
}

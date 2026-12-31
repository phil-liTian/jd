using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Fulu
{
    /// <summary>
    /// 获取福禄商品
    /// </summary>
    public class GetFuluProductListRequest:PageBase
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }    

        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get;set; }

        /// <summary>
        /// 商品编码
        /// </summary>
        public string ProductCode { get;set; }

        /// <summary>
        /// 商品类型
        /// </summary>
        public string ProductType { get;set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    /// <summary>
    /// 获取昂捷商品信息
    /// </summary>
    public class GetRIMSProductInfoModel
    {
        /// <summary>
        /// 商品编码
        /// </summary>
        public string c_gcode { get; set; }


        /// <summary>
        /// 商品名称
        /// </summary>
        public string c_name { get; set; }


        /// <summary>
        /// 零售价格
        /// </summary>
        public string c_price { get; set; }
    }
}

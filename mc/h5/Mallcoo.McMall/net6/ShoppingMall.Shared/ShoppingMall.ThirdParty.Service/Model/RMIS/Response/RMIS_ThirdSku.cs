using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Model.RMIS.Response
{
    /// <summary>
    /// 昂捷商品关联第三方sku 计算model
    /// </summary>
    public class RMIS_ThirdSku
    {
        /// <summary>
        /// sku名称
        /// </summary>
        public string SkuName { get; set; }
        /// <summary>
        /// sku编号
        /// </summary>
        public string SkuCode { get; set; }

        /// <summary>
        /// sku 价格
        /// </summary>
        public decimal SkuPrice { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        public int Quantity { get; set; }
    }
}

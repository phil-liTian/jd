using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.Custom.YOD.VO
{
    /// <summary>
    /// 商户列表
    /// </summary>
    public class YODGetShopListVO
    {
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 商户logo
        /// </summary>
        public string ShopLogo { get; set; }

        /// <summary>
        /// 商户Code
        /// </summary>
        public string ShopCode { get; set; }
    }
}

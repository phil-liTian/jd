using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.XinHe.Response
{
    /// <summary>
    /// 星河 储值卡支付获取交易单商户支付金额
    /// </summary>
    public class XinHeGetOrderShopModel
    {
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 支付金额
        /// </summary>
        public decimal PayAmount { get; set; }  
    }
}

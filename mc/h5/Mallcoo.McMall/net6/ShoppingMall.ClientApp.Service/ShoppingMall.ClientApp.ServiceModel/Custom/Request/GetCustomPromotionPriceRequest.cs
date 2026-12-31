using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Request
{
    /// <summary>
    /// 定制实时计算优惠金额接口入参
    /// </summary>
    public class GetCustomPromotionPriceRequest : GetPromotionPriceRequest
    {
        /// <summary>
        /// 选择寄存方式唯一标识
        /// </summary>
        public string DepositUniqueID { get; set; }
    }
}

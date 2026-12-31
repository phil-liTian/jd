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
        /// 使用的积分
        /// </summary>
        public decimal UseBonus { get; set; }


        /// <summary>
        /// 选择寄存方式唯一标识
        /// </summary>
        public string DepositUniqueID { get; set; }

        /// <summary>
        /// 0 获取用户可抵扣最大 积分  1 获取用户手动输入积分抵扣金额
        /// </summary>
        public int Type { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 前端展示类型
    /// </summary>
    public enum ClientShowType
    {
        /// <summary>
        /// 通联充值商品- 仅当前用户
        /// </summary>
        RechargeProduct_Limit= 10,

        /// <summary>
        /// 通联充值商品- 不限制
        /// </summary>
        RechargeProduct_NoLimit = 11,

        /// <summary>
        /// 西瓜券需授权协议
        /// </summary>
        XiGuaCoupon_Agreement= 20,

        /// <summary>
        /// 餐饮订单
        /// </summary>
        Repast_Order=30,

        /// <summary>
        /// 福禄商品展示
        /// </summary>
        Fulu_Product = 40,
    }
}

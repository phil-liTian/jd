using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    public enum ProductPrepaidType
    {
        /// <summary>
        /// 普通商品
        /// </summary>
        Common = 0,

        /// <summary>
        /// 储值卡
        /// </summary>
        Card = 1,

        /// <summary>
        /// 卡券，含卡券支持的猫酷券、微信券等
        /// </summary>
        Coupon = 2,

        /// <summary>
        /// 虚拟商品
        /// </summary>
        Virtual=3,

        /// <summary>
        /// 餐饮外卖商品
        /// </summary>
        TakeOut=4,
    }
}

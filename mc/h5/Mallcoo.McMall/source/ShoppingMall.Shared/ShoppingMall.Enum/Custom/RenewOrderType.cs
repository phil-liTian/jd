using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum.Custom
{
    /// <summary>
    /// 酒窖续费单类型
    /// </summary>
    public enum RenewOrderType
    {

        /// <summary>
        /// 下单
        /// </summary>
        Order=1,

        /// <summary>
        /// 续费
        /// </summary>
        Renew=2,

        /// <summary>
        /// 转库
        /// </summary>
        Change=3,

        /// <summary>
        /// 部分转库
        /// </summary>
        PartChange = 4,
    }
}

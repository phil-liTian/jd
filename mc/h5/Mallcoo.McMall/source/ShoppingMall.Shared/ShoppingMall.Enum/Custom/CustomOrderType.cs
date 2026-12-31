using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum.Custom
{
    /// <summary>
    /// 定制单类型
    /// </summary>
    public enum CustomOrderType
    {
        /// <summary>
        /// 正常订单
        /// </summary>
        [Description("正常订单")]
        Normal=1,

        /// <summary>
        /// 自用提货
        /// </summary>
        [Description("自用提货")]
        SelfBuy=2,

        /// <summary>
        /// 员工代下单 
        /// </summary>
        [Description("员工代下单")]
        StaffBuy=3,


        /// <summary>
        ///  平台代下单
        /// </summary>
        [Description("平台代下单")]
        SellorBuy=4,
    }
}

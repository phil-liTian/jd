using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
   /// <summary>
   /// 京东订单状态
   /// </summary>
    public enum JDOrderStatus
    {
        /// <summary>
        /// 已下单
        /// </summary>
       Created=100,

       /// <summary>
       /// 订单取消
       /// </summary>
       Canceled=200,

       /// <summary>
       /// 待发货
       /// </summary>
       WaitSend=400,

       /// <summary>
       /// 已发货
       /// </summary>
       Sent=410,

       /// <summary>
       /// 确认收货
       /// </summary>
       UserReceived=500,       
    }

    /// <summary>
    /// 京东支付状态
    /// </summary>
    public enum JDPayStatus
    {
        UnPayed=100,

        Payed=200,

        Returned=300,

        Returning=310
    }
}

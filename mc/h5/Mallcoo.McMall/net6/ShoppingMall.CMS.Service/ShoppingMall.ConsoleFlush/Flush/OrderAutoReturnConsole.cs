using ShoppingMall.CMS.Business.Flush;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ConsoleFlush.Flush
{

    /// <summary>
    /// 自动取消订单 自动退款
    /// </summary>
    public class OrderAutoReturnConsole
    {
        #region GetInstance
        private static Lazy<OrderAutoReturnConsole> _lazy = new Lazy<OrderAutoReturnConsole>(() => { return new OrderAutoReturnConsole(); });
        public static OrderAutoReturnConsole GetInstance
        {
            get { return _lazy.Value; }
        }
        private OrderAutoReturnConsole() { }
        #endregion 

        public void Flush() {

            //long mallId = 11086;
            //long shopId = 7777777;
            //long uid = 81950692;
            //long orderId = 2339977;
            //long orderDetailId = 2385870;

            long mallId = 10296;
            long shopId = 7777777;
            long uid = 3537470;
            long orderId = 1008482;
            long orderDetailId = 152282;

            OrderAutoReturnBusiness.GetInstance.Flush(mallId,shopId,uid,orderId,orderDetailId);

        }
    }
}

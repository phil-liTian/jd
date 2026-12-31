using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.General.Respository
{
    /// <summary>
    /// 订单发票信息
    /// </summary>
    public class OrderTradeInvoiceCommonRepository : ShoppingMallBaseRepository_Mongo<OrderTradeInvoice, long>
    {

        public OrderTradeInvoice GetOrderInvoice(long orderTradeId,long orderId) {
            return base.Get(x => x.OrderID == orderId || (x.OrderTradeID == orderTradeId && x.OrderID==0));
        }
    }
}

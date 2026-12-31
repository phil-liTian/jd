using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository
{
    /// <summary>
    /// 订单开票商品明细
    /// </summary>
    public class OrderInvoiceDetailRepository : ShoppingMallBaseRepository_Mongo<OrderInvoiceDetail, long>
    {
    }
}

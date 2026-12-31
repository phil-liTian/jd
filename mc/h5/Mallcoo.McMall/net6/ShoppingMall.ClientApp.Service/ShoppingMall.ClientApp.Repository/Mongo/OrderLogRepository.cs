using ShoppingMall.Entity.Other;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.Mongo
{
    /// <summary>
    /// 订单操作日志仓储
    /// </summary>
    public class OrderLogRepository : ShoppingMallBaseRepository_Mongo<OrderLog, long>
    {

    }
}

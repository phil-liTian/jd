using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.Repository.Mongo
{
    /// <summary>
    /// 订单生成事件任务
    /// </summary>
    public class OrderCreateEventTaskRepository : ShoppingMallBaseRepository_Mongo<OrderCreateEventTask, long>
    {
    }
}

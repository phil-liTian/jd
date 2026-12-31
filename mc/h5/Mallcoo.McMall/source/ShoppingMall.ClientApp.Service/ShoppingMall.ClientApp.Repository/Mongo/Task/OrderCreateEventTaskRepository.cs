using ShoppingMall.Entity;
using ShoppingMall.Entity.Task;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.Mongo.Task
{

    /// <summary>
    /// 订单生成事件任务
    /// </summary>
    public class OrderCreateEventTaskRepository : ShoppingMallBaseRepository_Mongo<OrderCreateEventTask, long>
    {
    }
}

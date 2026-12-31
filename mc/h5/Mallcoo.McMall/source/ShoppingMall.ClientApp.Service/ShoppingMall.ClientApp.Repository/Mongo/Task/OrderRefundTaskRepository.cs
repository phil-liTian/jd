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
    /// 用户申请退款后 自动审核与自动确认打款 任务
    /// </summary>
    public class OrderRefundTaskRepository : ShoppingMallBaseRepository_Mongo<OrderRefundTask, long>
    {

    }
}

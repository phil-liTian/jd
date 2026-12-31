using MongoDB.Driver;
using ShoppingMall.Entity.Task;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository
{
    /// <summary>
    /// 用户申请退款后 自动审核与自动确认打款 任务
    /// </summary>
    public class OrderRefundTaskRepository : ShoppingMallBaseRepository_Mongo<OrderRefundTask, long>
    {
        public void UpdateTask(long id, ExecuteStatusEnum executeStatus, DateTime time, string msg,int executeCount=1)
        {
            UpdateOne(x => x.ID == id, x => x.Set(t => t.ExecuteStatus, executeStatus).Set(t => t.ExecuteTime, time).Set(t => t.Msg, msg).Inc(t => t.ExecuteCount, executeCount));

        }
    }
}

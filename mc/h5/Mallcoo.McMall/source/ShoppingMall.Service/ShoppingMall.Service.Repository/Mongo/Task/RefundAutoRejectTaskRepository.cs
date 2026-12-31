using Mallcoo.Lib.Enum;
using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Task;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.Repository.Mongo.Task
{
    public class RefundAutoRejectTaskRepository : ShoppingMallBaseRepository_Mongo<RefundAutoRejectTask, string>
    {
        /// <summary>
        /// 直任务失败
        /// </summary>
        /// <param name="id"></param>
        /// <param name="message"></param>
        public void FailTask(string id, string message)
        {
            base.UpdateOne(x => x.ID == id, u => u.Set(x => x.Message, message).Set(x => x.UpdateTime, DateTime.Now));
        }
    }
}

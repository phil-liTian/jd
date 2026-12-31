using ShoppingMall.Entity;
using ShoppingMall.Entity.Other;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.Repository.Mongo
{
    public class PostSaleToMQTaskRepository : ShoppingMallBaseRepository_Mongo<PostSaleToMQTask, string>
    {
        /// <summary>
        /// 新增一条任务
        /// </summary>
        /// <param name="orderID"></param>
        public void AddTask(long orderID)
        {
            PostSaleToMQTask task = new PostSaleToMQTask()
            {
                OrderID = orderID
            };

            base.Insert(task);
        }
    }
}

using ShoppingMall.Entity.Task;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.Repository.Mongo.Task
{
    /// <summary>
    /// 佣金分账任务表 仓储
    /// </summary>
    public class BrokerageShareTaskRepository : ShoppingMallBaseRepository_Mongo<BrokerageShareTask, string>
    {

        /// <summary>
        /// 添加任务
        /// </summary>
        /// <param name="entity"></param>
        public void Add(BrokerageShareTask entity)
        {
            Insert(entity);
        }
    }
}

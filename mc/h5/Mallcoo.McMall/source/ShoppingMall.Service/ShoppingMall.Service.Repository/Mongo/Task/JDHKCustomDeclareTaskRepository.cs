using ShoppingMall.Entity.JDHK;
using ShoppingMall.Enum;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.Repository.Mongo.Task
{
    /// <summary>
    /// 海库清关任务表 仓储
    /// </summary>
    public class JDHKCustomDeclareTaskRepository : ShoppingMallBaseRepository_Mongo<JDHKCustomDeclareTask, string>
    {
        /// <summary>
        /// 新增一条指定订单的任务数据
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="orderID"></param>
        public void Add(long mallID, long orderID, ProductSource3TP productSource3TP)
        {
            JDHKCustomDeclareTask entity = new JDHKCustomDeclareTask()
            {
                MallID = mallID,
                OrderID = orderID,
                CreateTime = DateTime.Now,
                UpdateTime = DateTime.Now,
                ProductSource3TP= productSource3TP
            };
            Insert(entity);
        }
    }
}

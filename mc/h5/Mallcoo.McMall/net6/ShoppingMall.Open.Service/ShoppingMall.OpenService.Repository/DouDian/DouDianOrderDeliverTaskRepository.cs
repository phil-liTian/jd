using ShoppingMall.Entity.DouDian;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.OpenService.Repository.DouDian
{
    /// <summary>
    /// 抖店订单发货任务表 仓储
    /// </summary>
    public class DouDianOrderDeliverTaskRepository : ShoppingMallBaseRepository_Mongo<DouDianOrderDeliverTask, string>
    {
        /// <summary>
        /// 添加一条数据
        /// </summary>
        /// <param name="entity"></param>
        public void Add(DouDianOrderDeliverTask entity)
        {
            Insert(entity);
        }
    }
}

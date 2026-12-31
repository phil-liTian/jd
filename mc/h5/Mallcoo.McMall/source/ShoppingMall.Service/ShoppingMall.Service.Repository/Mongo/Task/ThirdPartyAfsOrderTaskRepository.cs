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
    /// 第三方异步交互退单任务表 仓储
    /// </summary>
    public class ThirdPartyAfsOrderTaskRepository : ShoppingMallBaseRepository_Mongo<ThirdPartyAfsOrderTask, string>
    {
        /// <summary>
        /// 新增一条数据
        /// </summary>
        /// <param name="entity"></param>
        public void Add(ThirdPartyAfsOrderTask entity)
        {
            Insert(entity);
        }
    }
}

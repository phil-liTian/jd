using ShoppingMall.Entity.Inventory;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository
{
    /// <summary>
    /// 订单提货券核销状态任务表
    /// </summary>
    public class PostDeliveryStateTaskRepository : ShoppingMallBaseRepository_Mongo<PostDeliveryStateTask, string>
    {
        
    }
}

using ShoppingMall.Entity.Inventory;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB
{
    /// <summary>
    /// 订单提货券核销状态任务表
    /// </summary>
    public class PostDeliveryStateTaskRepository : ShoppingMallBaseRepository_Mongo<PostDeliveryStateTask, string>
    {
        public void Add(PostDeliveryStateTask entity)
        {
            if(entity == null)
            {
                return;
            }
            Insert(entity);
        }
    }
}

using ShoppingMall.Entity;
using ShoppingMall.Entity.Task;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.Mongo
{
    /// <summary>
    /// 券解冻任务
    /// </summary>
    public class CouponOrderThawTaskRepository : ShoppingMallBaseRepository_Mongo<CouponOrderThawTask, long>
    {
        public void InsertTask(long mallID, long orderID, OrderExpand orderExpand)
        {
            var entity = new CouponOrderThawTask();
            entity.ExecuteTime = DateTime.Now.AddDays(orderExpand?.ThawDelayDays ?? 0);
            entity.MallID = mallID;
            entity.OrderID = orderID;
            entity.ThawType = orderExpand?.ThawType ?? Enum.ThawTypeEnum.OrderComplete;
            this.Insert(entity);
        }
    }
}

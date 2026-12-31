using ShoppingMall.Entity.Custom.YOD.TaskEntity;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository.Custom.YOD
{

    /// <summary>
    /// 经销商优惠返点任务
    /// </summary>
    public class OrderPromotionRebateTaskRepository : ShoppingMallCustomBaseRep_Mongo<OrderPromotionRebateTask, long>
    {
        public OrderPromotionRebateTask GetOne()
        {
            return Get(x => (x.ExecuteStatus == Enum.Custom.ExecuteStatusEnum.WaitExecute || x.ExecuteStatus == ExecuteStatusEnum.ExecuteFail) && x.ExecuteCount < 2, sortExp: x => x.ExecuteTime, sortType: MongoDB.Repository.SortType.Ascending);
        }
    }
}

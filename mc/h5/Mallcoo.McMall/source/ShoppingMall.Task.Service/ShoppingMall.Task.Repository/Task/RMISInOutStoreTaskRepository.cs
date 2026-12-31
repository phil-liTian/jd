using ShoppingMall.Entity.RMIS;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository
{
    /// <summary>
    /// 昂捷自提订单出库任务
    /// </summary>
    public class RMISInOutStoreTaskRepository : ShoppingMallBaseRepository_Mongo<RMISInOutStoreTask, long>
    {

    }
}

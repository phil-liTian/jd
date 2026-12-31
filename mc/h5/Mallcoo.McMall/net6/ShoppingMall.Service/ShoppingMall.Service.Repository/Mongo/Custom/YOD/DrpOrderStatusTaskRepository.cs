using ShoppingMall.Entity.Custom.YOD.TaskEntity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.Repository.Mongo.Custom.YOD
{
    /// <summary>
    /// 订单状态变更任务
    /// </summary>
    public class DrpOrderStatusTaskRepository : ShoppingMallCustomBaseRep_Mongo<DrpOrderStatusTask, long>
    {

    }
}

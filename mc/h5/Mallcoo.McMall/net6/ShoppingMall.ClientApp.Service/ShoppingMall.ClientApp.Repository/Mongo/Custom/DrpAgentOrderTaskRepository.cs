using ShoppingMall.Entity.Custom.YOD.TaskEntity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.Mongo.Custom
{
    /// <summary>
    /// 经销商 订单通知
    /// </summary>
    public class DrpAgentOrderTaskRepository : ShoppingMallCustomBaseRep_Mongo<DrpAgentOrderTask, long>
    {
    }
}

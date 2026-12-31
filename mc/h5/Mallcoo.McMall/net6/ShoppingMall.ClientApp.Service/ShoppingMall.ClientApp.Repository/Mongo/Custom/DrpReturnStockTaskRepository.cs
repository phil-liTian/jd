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
    /// 退还库存任务
    /// </summary>
    public class DrpReturnStockTaskRepository : ShoppingMallCustomBaseRep_Mongo<DrpReturnStockTask, long>
    {
    }
}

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
    /// 分销还库存任务
    /// </summary>
    public class DrpReturnStockTaskRepository : ShoppingMallCustomBaseRep_Mongo<DrpReturnStockTask, long>
    {
    }
}

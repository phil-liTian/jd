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
    /// 分销解冻任务
    /// </summary>
    public class DrpSubAmountTaskRepository : ShoppingMallCustomBaseRep_Mongo<DrpSubAccountTask, long>
    {
    }
}

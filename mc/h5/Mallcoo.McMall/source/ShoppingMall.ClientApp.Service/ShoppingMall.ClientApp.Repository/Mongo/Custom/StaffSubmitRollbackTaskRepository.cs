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
    /// 员工代下单回滚
    /// </summary>
    public class StaffSubmitRollbackTaskRepository : ShoppingMallCustomBaseRep_Mongo<StaffSubmitRollbackTask, long>
    {

    }
}

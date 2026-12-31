using ShoppingMall.Entity.Custom.YOD.TaskEntity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB.Custom
{
    /// <summary>
    /// 分销单生成任务
    /// </summary>
    public class DrpOrderCreateTaskRepository : ShoppingMallCustomBaseRep_Mongo<DrpOrderCreateTask, long>
    {
    }
}

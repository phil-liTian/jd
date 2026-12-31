using ShoppingMall.Entity.Custom.CustomTask;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.Mongo.Custom
{
    /// <summary>
    /// 定制活动数据添加任务
    /// </summary>
    public class CustomStatisticsTaskRepository : ShoppingMallCustomBaseRep_Mongo<CustomStatisticsTask, long>
    {
    }
}

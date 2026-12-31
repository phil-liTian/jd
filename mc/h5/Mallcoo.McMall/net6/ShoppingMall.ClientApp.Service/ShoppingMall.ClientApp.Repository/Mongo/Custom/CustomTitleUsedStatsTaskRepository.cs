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
    /// 定制主题与模板使用次数统计任务
    /// </summary>
    public class CustomTitleUsedStatsTaskRepository : ShoppingMallCustomBaseRep_Mongo<CustomTitleUsedStatsTask, long>
    {

    }
}

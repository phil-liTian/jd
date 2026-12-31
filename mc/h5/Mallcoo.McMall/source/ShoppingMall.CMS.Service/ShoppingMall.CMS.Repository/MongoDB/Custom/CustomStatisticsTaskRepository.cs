using ShoppingMall.Entity.Custom.CustomTask;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB.Custom
{

    /// <summary>
    /// 定制商品数据统计任务
    /// </summary>
    public class CustomStatisticsTaskRepository : ShoppingMallCustomBaseRep_Mongo<CustomStatisticsTask, long>
    {
    }
}

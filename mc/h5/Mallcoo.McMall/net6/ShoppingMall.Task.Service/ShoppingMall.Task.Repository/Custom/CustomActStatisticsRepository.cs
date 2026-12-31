using ShoppingMall.Entity.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository.Custom
{
    /// <summary>
    /// 定制商品活动数据统计
    /// </summary>
    public class CustomActStatisticsRepository : ShoppingMallCustomBaseRep_Mongo<CustomActivityStatistics, long>
    {
    }
}

using ShoppingMall.Entity.Custom.Curve;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository.Custom
{
    /// <summary>
    /// 每日商品价格统计任务
    /// </summary>
    public class SkuPriceRecordTaskRepository : ShoppingMallCustomBaseRep_Mongo<SkuPriceRecordTask, long>
    {

    }
}

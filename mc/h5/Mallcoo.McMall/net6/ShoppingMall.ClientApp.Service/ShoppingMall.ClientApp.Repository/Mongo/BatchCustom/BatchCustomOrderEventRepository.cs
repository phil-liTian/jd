using ShoppingMall.Entity.BatchCustom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.Mongo.BatchCustom
{
    /// <summary>
    /// 团单事件任务
    /// </summary>
    public class BatchCustomOrderEventRepository : ShoppingMallCustomBaseRep_Mongo<BatchCustomOrderEvent, long>
    {
    }
}

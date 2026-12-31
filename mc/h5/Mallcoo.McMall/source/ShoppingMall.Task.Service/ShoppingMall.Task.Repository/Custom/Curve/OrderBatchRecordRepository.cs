using ShoppingMall.Entity.Custom.Curve;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository.Custom.Curve
{
    /// <summary>
    ///  下单是酒批次号记录
    /// </summary>
    public class OrderBatchRecordRepository : ShoppingMallCustomBaseRep_Mongo<OrderBatchRecord, long>
    {
    }
}

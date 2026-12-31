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
    /// 批量下单自动退款任务
    /// </summary>
    public class BCOrderRefundTaskRepository : ShoppingMallCustomBaseRep_Mongo<BCOrderRefundTask, long>
    {
    }
}

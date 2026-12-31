using ShoppingMall.Entity.Tiktok;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.Repository.Mongo.Tiktok
{
    /// <summary>
    /// 抖音退款驳回任务
    /// </summary>
    public class TiktokAppletRefundAutoTaskRepository : ShoppingMallBaseRepository_Mongo<TiktokAppletRefundAutoTask, string>
    {
    }
}

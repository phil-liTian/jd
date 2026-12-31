using ShoppingMall.Entity.Custom.ERP;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.Mongo.Custom.ERP
{
    /// <summary>
    /// 订单状态变更任务
    /// </summary>
    public class CustomOrderStatusTaskRepository : ShoppingMallCustomBaseRep_Mongo<CustomOrderStatusTask, long>
    {
    }
}

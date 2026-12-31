using ShoppingMall.Entity.Custom;
using ShoppingMall.Entity.Custom.CustomTask;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.Mongo
{
    /// <summary>
    /// 定制订单来源任务
    /// </summary>
    public class CustomOrderSourceTaskRepository : ShoppingMallCustomBaseRep_Mongo<CustomOrderSourceTask, long>
    {

    }
}

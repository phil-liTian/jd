using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMallService.Business.Express
{
    /// <summary>
    /// 快递100订阅任务
    /// </summary>
    public class ExpressSubscribeTaskRepository : ShoppingMallBaseRepository_Mongo<ExpressSubscribeTask, long>
    {
    }
}

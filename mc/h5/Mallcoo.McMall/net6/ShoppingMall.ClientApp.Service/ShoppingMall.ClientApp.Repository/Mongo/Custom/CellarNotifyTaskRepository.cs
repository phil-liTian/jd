using ShoppingMall.Entity.Custom.CustomTask;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.Mongo.Custom
{
    /// <summary>
    /// 酒窖单过期提醒
    /// </summary>
    public class CellarNotifyTaskRepository : ShoppingMallCustomBaseRep_Mongo<WineCellarNotifyTask, long>
    {
    }
}

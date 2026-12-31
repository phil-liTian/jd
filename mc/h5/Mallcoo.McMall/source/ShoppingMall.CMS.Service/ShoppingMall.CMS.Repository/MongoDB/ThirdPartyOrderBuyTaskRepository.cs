using ShoppingMall.Entity.Record;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using MongoDB.Bson;
using ShoppingMall.Entity;

namespace ShoppingMall.CMS.Repository.MongoDB
{
    /// <summary>
    /// 第三方订单自主购买任务表
    /// </summary>
    public class ThirdPartyOrderBuyTaskRepository : ShoppingMallBaseRepository_Mongo<ThirdPartyOrderBuyTask, string>
    {
    }
}

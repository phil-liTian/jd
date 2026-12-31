using MongoDB.Driver;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.Mongo.Custom
{
    /// <summary>
    /// 续费订单
    /// </summary>
    public class RenewOrderRepository : ShoppingMallCustomBaseRep_Mongo<RenewOrder, long>
    {
        
    }
}

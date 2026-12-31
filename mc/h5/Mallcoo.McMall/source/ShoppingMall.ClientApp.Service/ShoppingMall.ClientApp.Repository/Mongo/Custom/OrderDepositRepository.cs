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
    /// 订单寄存配置
    /// </summary>
    public class OrderDepositRepository : ShoppingMallCustomBaseRep_Mongo<OrderDeposit, long>
    {
        
    }
}

using Mallcoo.Lib.Enum;
using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository
{
    /// <summary>
    /// 分销交易单
    /// </summary>
    public class DistributionTradeRepository : ShoppingMallBaseRepository_Mongo<DistributionTrade, long>
    {

    }
}

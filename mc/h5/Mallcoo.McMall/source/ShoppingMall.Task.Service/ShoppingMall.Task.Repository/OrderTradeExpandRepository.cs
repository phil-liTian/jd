using EntityFramework.Repository;
using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository
{
    /// <summary>
    /// 交易单拓展表
    /// </summary>
    public class OrderTradeExpandRepository : ShoppingMallBaseRepository_Mongo<OrderTradeExpand, long>
    {
     
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using ShoppingMall.Repository;

namespace ShoppingMall.ClientApp.Repository
{
    /// <summary>
    /// 交易分账明细 
    /// </summary>
    public class OrderDetailRebateRepository : ShoppingMallBaseRepository_Mongo<OrderDetailRebate, long>
    {
    }
}

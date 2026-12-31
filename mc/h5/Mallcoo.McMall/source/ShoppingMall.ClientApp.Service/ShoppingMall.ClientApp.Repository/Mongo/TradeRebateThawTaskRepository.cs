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
    /// 交易分账解冻任务仓储
    /// </summary>
    public class TradeRebateThawTaskRepository : ShoppingMallBaseRepository_Mongo<TradeRebateThawTask, string>
    {
    }
}

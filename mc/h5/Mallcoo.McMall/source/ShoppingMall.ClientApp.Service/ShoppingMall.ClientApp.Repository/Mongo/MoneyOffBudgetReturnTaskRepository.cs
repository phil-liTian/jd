using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.Mongo
{
    /// <summary>
    /// 满减预算退还任务
    /// </summary>
    public class MoneyOffBudgetReturnTaskRepository : ShoppingMallBaseRepository_Mongo<MoneyOffBudgetReturnTask, long>
    {
    }
}

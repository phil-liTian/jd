using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository
{
    /// <summary>
    /// 满减单商户预算
    /// </summary>
    public class MoneyOffBudgetRepository : ShoppingMallBaseRepository_Mongo<MoneyOffBudget, long>
    {
    }
}

using MongoDB.Driver;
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
    /// 满减扣减记录
    /// </summary>
    public class MoneyOffBudgetRecordRepository : ShoppingMallBaseRepository_Mongo<MoneyOffBudgetRecord, long>
    {
        
    }
}

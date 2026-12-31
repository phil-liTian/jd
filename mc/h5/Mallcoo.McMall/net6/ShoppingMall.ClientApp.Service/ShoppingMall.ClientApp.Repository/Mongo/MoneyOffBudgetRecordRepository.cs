using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;

namespace ShoppingMall.ClientApp.Repository.Mongo
{
    /// <summary>
    /// 满减扣减记录
    /// </summary>
    public class MoneyOffBudgetRecordRepository : ShoppingMallBaseRepository_Mongo<MoneyOffBudgetRecord, long>
    {

    }
}

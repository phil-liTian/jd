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
    ///     满减/满折活动。
    /// </summary>
    public class MoneyOffRepository : ShoppingMallBaseRepository_Mongo<MoneyOff, long>
    {
    }
}

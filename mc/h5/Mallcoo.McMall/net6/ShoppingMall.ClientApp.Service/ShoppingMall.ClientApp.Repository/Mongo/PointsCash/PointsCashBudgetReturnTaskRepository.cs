using ShoppingMall.Entity;
using ShoppingMall.Entity.PointsCash;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.Mongo.PointsCash
{
    /// <summary>
    /// 积分抵现预算退还任务
    /// </summary>
    public class PointsCashBudgetReturnTaskRepository: ShoppingMallBaseRepository_Mongo<PointsCashBudgetReturnTask, long>
    {
    }
}

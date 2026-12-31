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
    /// 自提过期任务
    /// </summary>
    public class PickUpTaskRepository : ShoppingMallBaseRepository_Mongo<PickUpTask, string>
    {
    }
}

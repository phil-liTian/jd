using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB
{
    /// <summary>
    /// 订单取消任务
    /// </summary>
    public class UnPayOrderCancelTaskRepository : ShoppingMallBaseRepository_Mongo<UnPayOrderCancelTask, long>
    {
    }
}

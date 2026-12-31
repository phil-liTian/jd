using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;

namespace ShoppingMall.Task.Repository
{
    /// <summary>
    /// 订单受理任务
    /// </summary>
    public class OrderAcceptTaskRepository : ShoppingMallBaseRepository_Mongo<OrderAcceptTask, long>
    {
    }
}

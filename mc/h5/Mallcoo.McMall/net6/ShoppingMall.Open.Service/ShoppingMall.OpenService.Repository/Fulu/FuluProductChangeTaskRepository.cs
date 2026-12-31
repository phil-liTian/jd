using ShoppingMall.Entity.Fulu;
using ShoppingMall.Repository.Mongo;

namespace ShoppingMall.OpenService.Repository.Fulu
{
    /// <summary>
    /// 福禄商品变更通知任务
    /// </summary>
    public class FuluProductChangeTaskRepository : ShoppingMallBaseRepository_Mongo<FuluProductChangeTask, long>
    {
    }
}

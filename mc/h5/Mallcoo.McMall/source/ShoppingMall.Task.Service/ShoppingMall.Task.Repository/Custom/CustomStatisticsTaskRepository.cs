using ShoppingMall.Entity.Custom.CustomTask;
using ShoppingMall.Repository.Mongo;

namespace ShoppingMall.Task.Repository.Custom
{
    /// <summary>
    /// 定制商品数据统计任务
    /// </summary>
    public class CustomStatisticsTaskRepository : ShoppingMallCustomBaseRep_Mongo<CustomStatisticsTask, long>
    {

    }
}

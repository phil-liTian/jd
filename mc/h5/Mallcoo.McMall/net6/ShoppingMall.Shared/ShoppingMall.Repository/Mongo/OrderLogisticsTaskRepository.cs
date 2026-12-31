using ShoppingMall.Entity;


namespace ShoppingMall.Repository.Mongo
{
    /// <summary>
    /// 获取物流轨迹任务
    /// </summary>
    public class OrderLogisticsTaskRepository : ShoppingMallBaseRepository_Mongo<OrderLogisticsTask, long>
    {
        /// <summary>
        /// 获取待执行任务
        /// </summary>
        /// <param name="limit"></param>
        /// <returns></returns>
        public List<OrderLogisticsTask> GetList(int limit) {
            var filter = Filter.Where(x => x.ExecuteStatus == Enum.Custom.ExecuteStatusEnum.WaitExecute);
            var sort = Sort.Ascending(x => x.ExecuteTime);
            return GetList(filter: filter, sort: sort, limit: limit);
        }
    }
}

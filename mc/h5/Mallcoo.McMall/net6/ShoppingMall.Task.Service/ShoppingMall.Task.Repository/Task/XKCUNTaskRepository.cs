using Mc.Mall.Enum;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository.Mongo;

namespace ShoppingMall.Task.Repository
{
    /// <summary>
    /// 享库存回调任务
    /// </summary>
    public class XKCUNTaskRepository : ShoppingMallBaseRepository_Mongo<XKCUNTask, long>
    {
        public XKCUNTask GetOneTask(XKCUNTaskType type)
        {
            var filter = Filter.Where(x => x.TaskType == type && x.Status == Status.Normal && x.ExecuteCount < 3);
            var sort = Sort.Ascending(x => x.CreateTime);
            return base.Get(filter: filter, sort: sort);
        }
    }
}

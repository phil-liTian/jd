using Mc.PayCenter.Entity.GoodsTag;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    /// <summary>
    /// GoodsTag享受优惠回滚任务仓储
    /// </summary>
    public interface IGoodsTagEnjoyFavorRollbackTaskRepository : IMongoRepository<GoodsTagEnjoyFavorRollbackTask, string>
    {
        /// <summary>
        /// 获取一个任务
        /// </summary>
        /// <param name="timeOfLock"></param>
        /// <returns></returns>
        Task<GoodsTagEnjoyFavorRollbackTask> GetOneTask(int timeOfLock);
    }
}

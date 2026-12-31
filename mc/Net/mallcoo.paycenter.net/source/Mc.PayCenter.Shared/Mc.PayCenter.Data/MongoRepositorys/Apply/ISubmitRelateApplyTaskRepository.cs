using Mc.PayCenter.Entity;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    /// <summary>
    /// 关联商户进件任务仓储
    /// </summary>
    public interface ISubmitRelateApplyTaskRepository : IMongoRepository<SubmitRelateApplyTask, long>
    {
        /// <summary>
        /// 获取等待的任务列表
        /// </summary>
        /// <param name="pageSize"></param>
        /// <param name="lastId"></param>
        /// <returns></returns>
        Task<List<SubmitRelateApplyTask>> GetWaittingTask(int pageSize, string lastId);
        /// <summary>
        /// 获取一个任务
        /// </summary>
        /// <param name="timeOfLock"></param>
        /// <returns></returns>
        Task<SubmitRelateApplyTask> GetOneTask(int timeOfLock);
    }
}

using Mc.PayCenter.Entity.TaskModel;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    public interface IAppNotifyTaskRepository:IMongoRepository<AppNotifyTaskModel,String>
    {
        Task<List<AppNotifyTaskModel>> GetWaitingTask(int pageSize, string lastId);
        Task<AppNotifyTaskModel> GetOneJob(int timeOfLock);
        /// <summary>
        /// 获取一条记录
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<AppNotifyTaskModel> DequeueTaskAsync(string id);

        /// <summary>
        /// 释放一条记录
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task UnDequeueTaskAsync(string id);

        /// <summary>
        /// 批次获取列表
        /// </summary>
        /// <param name="limit"></param>
        /// <returns></returns>
        Task<List<AppNotifyTaskModel>> GetBatchListAsync(int limit = 1000);
        /// <summary>
        /// 入队列失败
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        Task EnqueueFailAsync(List<string> ids);
        /// <summary>
        /// 入队列成功
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        Task EnqueueSuccessAsync(List<string> ids);
    }
}

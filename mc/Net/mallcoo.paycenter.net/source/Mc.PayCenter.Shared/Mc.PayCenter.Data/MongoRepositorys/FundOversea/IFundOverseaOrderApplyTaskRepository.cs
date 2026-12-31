using Mc.PayCenter.Entity.FundOversea;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    public interface IFundOverseaOrderApplyTaskRepository : IMongoRepository<FundOverseaOrderApplyTask, string>
    {
        /// <summary>
        /// 获取一个任务
        /// </summary>
        /// <param name="timeOfLock"></param>
        /// <returns></returns>
        Task<FundOverseaOrderApplyTask> GetOneTask(int timeOfLock);

    }
}

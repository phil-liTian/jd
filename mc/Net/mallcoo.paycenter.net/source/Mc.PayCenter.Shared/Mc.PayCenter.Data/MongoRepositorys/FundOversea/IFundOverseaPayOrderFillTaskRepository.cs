using Mc.PayCenter.Entity;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{

    /// <summary>
    /// 资金出境订单填充任务仓储
    /// </summary>
    public interface IFundOverseaPayOrderFillTaskRepository : IMongoRepository<FundOverseaPayOrderFillTask, string>
    {
        /// <summary>
        /// 获取任务
        /// </summary>
        /// <param name="secons"></param>
        /// <returns></returns>
        Task<FundOverseaPayOrderFillTask> GetOneTask(int secons);
    }
}

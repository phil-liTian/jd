using Mc.PayCenter.Entity.Sharing;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository
{
    /// <summary>
    /// 分账任务仓储
    /// </summary>
    [DependencyIoc(typeof(SharingProfitOrderTaskRepository))]
    public class SharingProfitOrderTaskRepository : BaseRepositoryAsync<SharingProfitOrderTask, String>
    {

    }
}

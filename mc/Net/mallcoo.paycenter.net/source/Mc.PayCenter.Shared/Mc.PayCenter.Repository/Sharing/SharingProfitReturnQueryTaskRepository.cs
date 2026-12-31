using Mc.PayCenter.Entity;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository
{
    /// <summary>
    /// 分账回退查询任务仓储
    /// </summary>
    [DependencyIoc(typeof(SharingProfitReturnQueryTaskRepository))]
    public class SharingProfitReturnQueryTaskRepository : BaseRepositoryAsync<SharingProfitReturnQueryTask, String>
    {

    }
}

using Mc.PayCenter.Entity;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository
{
    /// <summary>
    /// 刷数据
    /// </summary>
    [DependencyIoc(typeof(TransferApplyDataTaskRepository))]
    public class TransferApplyDataTaskRepository : BaseRepositoryAsync<TransferApplyDataTask, long>
    {

    }
}

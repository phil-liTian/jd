using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository
{
    /// <summary>
    /// 进件查询结算信息状态任务仓储
    /// </summary>
    [DependencyIoc(typeof(ApplyMentQuerySettlementTaskRepository))]
    public class ApplyMentQuerySettlementTaskRepository : BaseRepositoryAsync<ApplyMentQuerySettlementTask, long>
    {

    }
}

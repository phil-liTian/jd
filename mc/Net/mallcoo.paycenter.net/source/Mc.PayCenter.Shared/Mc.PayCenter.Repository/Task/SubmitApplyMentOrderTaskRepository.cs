using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository.Task
{
    /// <summary>
    /// 提交进件工单任务仓储(支持多渠道)
    /// </summary>
    [DependencyIoc(typeof(SubmitApplyMentOrderTaskRepository))]
    public class SubmitApplyMentOrderTaskRepository : BaseRepositoryAsync<SubmitApplyMentOrderTask, long>
    {

    }
}

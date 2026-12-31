using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository.Task
{
    /// <summary>
    /// 创建进件工单任务仓储(仅支持微信电商收付通)
    /// </summary>
    [DependencyIoc(typeof(CreateApplyMentOrderTaskRepository))]
    public class CreateApplyMentOrderTaskRepository : BaseRepositoryAsync<CreateApplyMentOrderTask, long>
    {

    }
}

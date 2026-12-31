using Mc.PayCenter.Entity;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository
{
    /// <summary>
    /// 增开进件任务仓储(新)
    /// </summary>
    [DependencyIoc(typeof(AddtionalOpenApplyMentTaskRepository))]
    public class AddtionalOpenApplyMentTaskRepository : BaseRepositoryAsync<AddtionalOpenApplyMentTask, long>
    {

    }
}

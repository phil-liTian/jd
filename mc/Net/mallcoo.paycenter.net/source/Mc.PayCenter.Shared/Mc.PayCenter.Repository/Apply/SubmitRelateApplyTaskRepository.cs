using Mc.PayCenter.Entity;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository
{
    /// <summary>
    /// 提交关联申请任务仓储
    /// </summary>
    [DependencyIoc(typeof(SubmitRelateApplyTaskRepository))]
    public class SubmitRelateApplyTaskRepository : BaseRepositoryAsync<SubmitRelateApplyTask, long>
    {

    }
}

using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(RefundTaskRepository))]
    public class RefundTaskRepository: BaseRepositoryAsync<RefundTask, String>
    {
    }
}

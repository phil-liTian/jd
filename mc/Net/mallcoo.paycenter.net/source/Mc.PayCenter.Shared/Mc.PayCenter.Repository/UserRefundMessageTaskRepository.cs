using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(UserRefundMessageTaskRepository))]
    public class UserRefundMessageTaskRepository : BaseRepositoryAsync<UserRefundMessageTaskModel, String>
    {
    }
}

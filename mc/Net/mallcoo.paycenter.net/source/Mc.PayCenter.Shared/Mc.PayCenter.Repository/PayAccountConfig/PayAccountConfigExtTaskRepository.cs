using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository.PayAccountConfig
{
    [DependencyIoc(typeof(PayAccountConfigExtTaskRepository))]
    public class PayAccountConfigExtTaskRepository: BaseRepositoryAsync<PayAccountConfigExtTask, long>
    {

    }
}

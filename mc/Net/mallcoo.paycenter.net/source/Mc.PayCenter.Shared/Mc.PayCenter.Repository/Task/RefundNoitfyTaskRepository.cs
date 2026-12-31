using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository.Task
{
    [DependencyIoc(typeof(RefundNoitfyTaskRepository))]
    public class RefundNoitfyTaskRepository :BaseRepositoryAsync<AppRefundNotifyTaskModel, String>
    {
        
       

    }
}

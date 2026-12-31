using Mc.PayCenter.Entity.Logs;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(OrderLogRepository))]
    public class OrderLogRepository: BaseRepositoryAsync<OrderLog,long>
    {
    }
}

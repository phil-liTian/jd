using Mc.PayCenter.Entity.OffLineModels;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository.OfflineConsume
{
    [DependencyIoc(typeof(OffLineConsumeBonusTaskRepository))]
    public class OffLineConsumeBonusTaskRepository : BaseRepositoryAsync<OffLineConsumeBonusTask, long>
    {

    }
}

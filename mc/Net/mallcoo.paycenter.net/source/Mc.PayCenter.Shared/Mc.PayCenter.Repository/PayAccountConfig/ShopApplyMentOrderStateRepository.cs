using Mc.PayCenter.Entity.PayAccountConfig;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository.PayAccountConfig
{
    [DependencyIoc(typeof(ShopApplyMentOrderStateRepository))]
    public class ShopApplyMentOrderStateRepository : BaseRepositoryAsync<ShopApplyMentOrderState, string>
    {

    }
}

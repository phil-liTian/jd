using Mc.PayCenter.Entity;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository
{
    /// <summary>
    /// 京东进件状态表仓储
    /// </summary>
    [DependencyIoc(typeof(JdaShopApplyMentOrderStateRepository))]
    public class JdaShopApplyMentOrderStateRepository : BaseRepositoryAsync<JdaShopApplyMentOrderState, string>
    {

    }
}

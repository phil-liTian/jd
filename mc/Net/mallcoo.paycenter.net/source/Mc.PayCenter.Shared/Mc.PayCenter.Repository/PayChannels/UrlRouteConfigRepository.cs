using Mc.PayCenter.Entity.PayChannels;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository.PayChannels
{
    /// <summary>
    /// 地址路由配置
    /// </summary>
    [DependencyIoc(typeof(UrlRouteConfigRepository))]
    public class UrlRouteConfigRepository : BaseRepositoryAsync<UrlRouteConfig, long>
    {

    }
}

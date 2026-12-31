using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Repository.Mongo;
using Mallcoo.OPService.Entity;

namespace Mallcoo.LiteApp.Job.Repository
{
    /// <summary>
    /// 小程序appid appsecret配置
    /// </summary>

    [DependencyIoc(typeof(WxMiniAppConfigRepository))]

    public class WxMiniAppConfigRepository : OPServiceRepository_Mongo<WxMiniAppConfig, long>
    {
        /// <summary>
        ///  获取所有有效的而且开启 token获取的配置
        /// </summary>
        /// <returns></returns>
        public async Task<List<WxMiniAppConfig>> GetAllWxMiniAppConfig()
        {
            var filter = Filter.And(Filter.Eq(nameof(WxMiniAppConfig.Status), 1), Filter.Eq(nameof(WxMiniAppConfig.IsOpenGetToken), true));
            return await base.GetListAsync(filter: filter);
        }
    }
}

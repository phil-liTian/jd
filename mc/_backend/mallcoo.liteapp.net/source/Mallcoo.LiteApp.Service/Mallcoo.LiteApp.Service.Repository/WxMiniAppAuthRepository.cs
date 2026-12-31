using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Enum;
using Mallcoo.LiteApp.Repository.Mongo;
using Mallcoo.OPService.Entity.WxMini;

namespace Mallcoo.LiteApp.Service.Repository
{

    [DependencyIoc(typeof(WxMiniAppAuthRepository))]
    public class WxMiniAppAuthRepository : OPServiceRepository_Mongo<WxMiniAppAuth, long>
    {
        /// <summary>
        /// 获取开放平台小程序列表
        /// </summary>
        /// <returns></returns>
        public async Task<List<WxMiniAppAuth>> GetOpLiteAppList(long mallId)
        {
            var filter = Filter.Eq(nameof(WxMiniAppAuth.Status), Status.Normal) & Filter.Where(l => l.MallIDs.Contains(mallId));
            var list = await this.GetListAsync(filter);
            return list;
        }

        /// <summary>
        /// 获取小程序授权信息
        /// </summary>
        /// <returns></returns>
        public async Task<WxMiniAppAuth> GetOpAppAuthMessage(string appId)
        {
            var filter = Filter.Where(l => l.Authorizer_Appid == appId && l.Status == Status.Normal);
            return await this.GetAsync(filter);
        }

        /// <summary>
        /// 通过原始id获取appId
        /// </summary>
        /// <param name="userName"></param>
        /// <returns></returns>
        public async Task<WxMiniAppAuth> GetOpAppAuthMessageByUserName(string userName)
        {
            var filter = Filter.Where(l => l.AuthorizerInfo != null && l.AuthorizerInfo.user_name == userName && l.Status == Status.Normal);
            return await this.GetAsync(filter);
        }

    }
}

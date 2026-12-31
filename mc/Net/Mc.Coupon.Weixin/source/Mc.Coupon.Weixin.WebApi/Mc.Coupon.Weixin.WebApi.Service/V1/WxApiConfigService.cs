using Mc.Coupon.Weixin.API.Repository.WxCoupon;
using Mc.Coupon.Weixin.Entity.Config;
using System.Threading.Tasks;

namespace Mc.Coupon.Weixin.Api.Service.V1
{
    public class WxApiConfigService
    {
        private static WxApiConfigRepoAsync configRepo
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<WxApiConfigRepoAsync>(); }
        }
        /// <summary>
        /// 获取商场的微信API配置，证书。商户号等。。。
        /// </summary>
        /// <param name="malld"></param>
        /// <returns></returns>
        public static async Task<WxApiConfig> GetConfig(long malld)
        {
            return await configRepo.GetAsync(a => a.MallID == malld);
        }
    }
}
using Mc.CatCoupon.API.Business;
using Mc.CatCoupon.API.ContractModel;
using Mc.CatCoupon.API.Repository;
using Mc.CatCoupon.Entity;
using Mc.CatCoupon.Util;
using Microsoft.Extensions.DependencyInjection;

namespace Mc.CatCoupon.API.Service
{
    /// <summary>
    /// 首页banner的配置
    /// </summary>
    [DependencyIoc(typeof(PageConfigService))]
    public class PageConfigService
    {
        private static BannerConfigRepository bannerConfigRepository = GlobalAppContext.ServiceProvider.GetRequiredService<BannerConfigRepository>();

        /// <summary>
        /// 设置基础值
        /// </summary>
        /// <returns></returns>
        public async Task Init()
        {
            var defaultConfig = await bannerConfigRepository.GetDefaultBannerConfig(Enum.MenuChannel.MiniApp);
            if (defaultConfig != null)
            {
                return;
            }

            BannerConfig bannerConfig = new BannerConfig()
            {
                ExceptMallIds = new List<long>(),
                MallId = 0,
                MiniAppConfig = new MiniAppConfig()
                {
                    AppId = "wxcb823d713276a10d",
                    ExtraData = "",
                    Path = "page/landing/landing?jumpPage=merchant-introv2&jumpType=2&webankAppId=W9881642&secondId=daogou",
                },
                RedirectType = Enum.MenuChannel.MiniApp,
                Source = Enum.MenuChannel.MiniApp,
                Title = "微众银行",
                Url = "",
                ImageUrl = "sp_mall/60/te/c6/c6-e58e-4dc1-be51-b289d03fcc17.png"
            };
            await bannerConfigRepository.InsertAsync(bannerConfig);
        }

        /// <summary>
        /// 设置全局配置排除的mallId
        /// </summary>
        /// <returns></returns>
        public async Task<ContractModel.APIResponse<SetExceptMallResponse>> SetExceptionMall(SetExceptMallRequest request)
        {
            if (request.MallId < 1 || request.Source == Enum.MenuChannel.None)
            {
                throw new McException(ClientCode.APIClientCode.None);
            }
            await bannerConfigRepository.SetExceptMall(request.Source, request.MallId, request.IsExcept);
            return ContractModel.APIResponse<SetExceptMallResponse>.Success(new SetExceptMallResponse());
        }

        /// <summary>
        /// 获取banner的配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ContractModel.APIResponse<BannerConfigResponse>> GetBannerConfig(GetBannerConfigRequest request)
        {
            if (request.MallId < 1 || request.Source == Enum.MenuChannel.None)
            {
                throw new McException(ClientCode.APIClientCode.None);
            }

            var bannerConfig = await bannerConfigRepository.GetMallBannerConfig(request.MallId, request.Source);
            if (bannerConfig == null)
            {
                bannerConfig = await bannerConfigRepository.GetDefaultBannerConfig(request.Source);
                if (bannerConfig == null || bannerConfig.ExceptMallIds.Contains(request.MallId)) //存在排除商场中
                {
                    //抛出异常
                    throw new McException(ClientCode.APIClientCode.BannerNotSet);
                }
            }
            return ContractModel.APIResponse<BannerConfigResponse>.Success(new BannerConfigResponse()
            {
                MiniAppParams = new BannerConfigMiniAppResponse()
                {
                    AppId = bannerConfig.MiniAppConfig?.AppId,
                    ExtraData = bannerConfig.MiniAppConfig?.ExtraData,
                    Path = bannerConfig.MiniAppConfig?.Path,
                },
                Title = bannerConfig.Title,
                Url = bannerConfig.Url,
                ImageUrl = bannerConfig.ImageUrl,
                RedirectType = bannerConfig.RedirectType
            });

        }
    }
}

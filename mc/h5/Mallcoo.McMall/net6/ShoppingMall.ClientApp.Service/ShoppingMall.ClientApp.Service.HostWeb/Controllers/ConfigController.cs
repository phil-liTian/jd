using Microsoft.AspNetCore.Mvc;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.Response;

namespace ShoppingMall.ClientApp.Service.HostWeb.Controllers
{
    /// <summary>
    /// 项目配置
    /// </summary>
    [Route("[controller]/[action]")]
    public class ConfigController : BaseApiController
    {
        MallConfigService mallConfigService;
        public ConfigController()
        {
            this.mallConfigService = new MallConfigService();
        }
        /// <summary>
        /// 获取MallConfig对象
        /// </summary>
        /// <param name="mid">MallID</param>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel<MallConfigSModel> GetMallConfigByMallID()
        {
            return mallConfigService.GetByMallID(MallID, ShopID);
        }

        #region 获取商场配置的自定义名称
        /// <summary>
        /// 获取商场配置的自定义名称
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel<string> GetMallCustomName()
        {
            return mallConfigService.GetMallCustomName(MallID);
        }
        #endregion

        /// <summary>
        ///  获取商场邀请好友分享配置
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel<GetShareConfigDto> GetShareConfig()
        {
            return mallConfigService.GetShareConfig(MallID);
        }


        /// <summary>
        /// 获取西瓜券隐私协议
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel<ThirdAgreementDto> GetXGAgreement(long mallId)
        {
            return ThirdAgreementService.GetInstance.GetAgreement(Enum.ThirdApiType.XiGuaCoupon);
        }
    }
}
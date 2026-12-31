using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;

namespace ShoppingMall.ClientApp.Service.HostWeb.Controllers
{
    /// <summary>
    /// 项目配置
    /// </summary>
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
        public ResponseModel<GetShareConfigDto> GetShareConfig() {
            return mallConfigService.GetShareConfig(MallID);
        }
    }
}
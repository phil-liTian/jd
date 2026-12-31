using Microsoft.AspNetCore.Mvc;
using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.ClientApp.ServiceModel;

namespace ShoppingMall.ClientApp.Service.HostWeb.Controllers
{
    /// <summary>
    /// 商场相关接口
    /// </summary>
    [Route("[controller]/[action]")]
    public class MallController : BaseApiController
    {

        /// <summary>
        /// 获取商场会员卡等级配置
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel<List<GetMallCardConfigModel>> GetMallCardConfig()
        {
            return MallConfigService.GetInstance.GetMallCardConfig(MallID);
        }
    }
}

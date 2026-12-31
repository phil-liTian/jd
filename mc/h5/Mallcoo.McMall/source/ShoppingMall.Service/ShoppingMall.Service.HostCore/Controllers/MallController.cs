using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.Config;
using System.Web.Http;

namespace ShoppingMall.Service.HostCore.Controllers
{
    /// <summary>
    /// 商场相关
    /// </summary>
    [RoutePrefix("Mall")]
    public class MallController : BaseApiController
    {

        /// <summary>
        /// 获取商场配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Config/GetInfo")]
        public ResponseModel<MallConfigModel> GetConfig(MallConfigRequest request) {
            return Config.MallConfigService.GetInstance.GetConfig(request);
        }
    }
}

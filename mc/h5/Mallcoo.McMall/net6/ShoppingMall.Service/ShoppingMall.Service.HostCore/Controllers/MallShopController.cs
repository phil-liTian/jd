using Microsoft.AspNetCore.Mvc;
using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.Request;
using ShoppingMall.ContractModel.Response;
using ShoppingMall.Service.Config;

namespace ShoppingMall.Service.HostCore.Controllers
{
    /// <summary>
    /// 商场商户列表
    /// </summary>
    [Route("")]
    public class MallShopController : BaseApiController
    {
        /// <summary>
        /// 获取商场商户列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Mall/Shop/GetList")]
        public ResponseModel<List<ShopDto>> GetMallShopList(GetMallShopRequest request)
        {
            return MallShopService.GetInstance.GetMallShopList(request);
        }
    }
}

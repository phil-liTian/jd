using Microsoft.AspNetCore.Mvc;
using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.Request;
using ShoppingMall.ContractModel.Response;
using ShoppingMall.Service.Other;

namespace ShoppingMall.Service.HostCore.Controllers
{
    /// <summary>
    /// 获取省市区相关
    /// </summary>
    [Route("[controller]/[action]")]
    public class RegionController : BaseApiController
    {

        /// <summary>
        /// 获取省市区数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel<GetRegionDTO> GetRegions(GetRegionRequest request)
        {
            return RegionService.GetInstance.GetRegions(request);
        }
    }
}

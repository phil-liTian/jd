using Microsoft.AspNetCore.Mvc;
using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.GIS;
using ShoppingMall.Service.GIS;

namespace ShoppingMall.Service.HostCore.Controllers
{
    /// <summary>
    /// 腾讯地址api 接口
    /// </summary>
    [Route("[controller]/[action]")]
    public class GISController : BaseApiController
    {
        /// <summary>
        /// 根据经纬度获取 省市区信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel<GetLocatDto> GetLocat(GetLocatRequest request) {
            return GISService.GetInstance.GetLocat(request.Lat, request.Ing);
        }
    }
}

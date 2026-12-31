using Microsoft.AspNetCore.Mvc;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.Custom.Request;
using ShoppingMall.ClientApp.ServiceModel.Custom.Response;
using ShoppingMall.Enum.Custom;

namespace ShoppingMall.ClientApp.Service.HostWeb.Controllers.Custom
{
    /// <summary>
    /// 定制相关
    /// </summary>
    [Route("[controller]/[action]")]
    public class CustomConfigController : BaseApiController
    {

        /// <summary>
        /// 获取寄存配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel<GetDepositConfigModel> GetDepositConfig(GetDepositConfigRequest request)
        {
            return CustomService.GetInstance.GetDepositConfig(request);
        }

        /// <summary>
        /// 根据 酒标以及酒标背景Id 获取 合成图
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel<GetPrePhotoModel> GetPrePhoto(GetPrePhotoRequest request)
        {
            return CustomService.GetInstance.GetPrePhoto(request.MallID, request.WineLabelID, request.WineLabelBackID,BottleType.liquor.ToString());
        }


    }
}

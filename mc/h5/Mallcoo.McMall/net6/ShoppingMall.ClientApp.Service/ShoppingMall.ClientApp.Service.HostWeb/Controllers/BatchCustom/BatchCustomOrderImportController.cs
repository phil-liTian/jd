using Microsoft.AspNetCore.Mvc;
using ShoppingMall.ClientApp.Service.BatchCustom;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.BatchCustom.Request;
using ShoppingMall.ClientApp.ServiceModel.Custom.Response;

namespace ShoppingMall.ClientApp.Service.HostWeb.Controllers.BatchCustom
{
    /// <summary>
    /// 批量下单导出记录
    /// </summary>
    [Route("[controller]/[action]")]
    public class BatchCustomOrderImportController : BaseApiController
    {
        /// <summary>
        /// 获取3D预览数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel<GetOrderPreDataModel> GetPreData(GetImportPreDataRequest request)
        {
            return BCOrderImportService.GetInstance.GetPreData(request);
        }
    }
}

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.ClientApp.Service.HostWeb.Filters;
using ShoppingMall.ContractModel.ShoppingService.Order;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.Services;

namespace ShoppingMall.ClientApp.Service.HostWeb.Controllers
{
    /// <summary>
    /// 订单核销
    /// </summary>
    [Route("Order/Verify")]
    public class OrderVerifyController : BaseApiController
    {

        /// <summary>
        /// 自提核销查询订单信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        [Route("Query")]
        public async Task<ResponseModel<VerifyQueryModel>> VerifyQueryAsync(GetPickUpOrderInfoRequest request)
        {
            return await OrderVerifyService.GetInstance.VerifyQuery(request, UID);
        }

        /// <summary>
        /// 自提码验证
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        [Route("Verify")]
        public async Task<ResponseModel<List<OrderPickUpResult>>> VerifyAsync(PickUpOrderVerifyRequest request) {
            return await OrderVerifyService.GetInstance.VerifyAsync(request, UID);
        }
    }
}

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.ContractModel;
using ShoppingMall.Service.ChengQuan;
using ShoppingMall.Service.HostCore.Filters;
using ShoppingMall.ContractModel.ThirdPlatform.ChengQuan.Response;
using ShoppingMall.ContractModel.ThirdPlatform.ChengQuan.Request;
using ShoppingMall.ContractModel.ThirdPlatform.ChengQuan.Model;

namespace ShoppingMall.Service.HostCore.Controllers.ThirdPlatform
{
    /// <summary>
    /// 退单
    /// </summary>
    [ApiController]
    [OpenApiExceptionFilter]
    [Route("third")]
    public class OutRefundController : ControllerBase
    {

        /// <summary>
        /// 退单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("virtual/order/refund")]
        public ResponseModel<VirtualOrderRefundModel> OrderRefund([FromBody] VirtualOrderRefundRequest request)
        {
            return VirtualRefundService.GetInstance.OrderRefund(request);
        }

        /// <summary>
        /// 退单查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("virtual/refund/query")]
        public ResponseModel<VirtualQueryRefundModel> QueryRefund([FromBody] VirtualQueryRefundRequest request)
        {
            return VirtualRefundService.GetInstance.QueryRefund(request);
        }
    }
}

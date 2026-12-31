using Microsoft.AspNetCore.Mvc;
using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.ThirdPlatform.ChengQuan.Request;
using ShoppingMall.ContractModel.ThirdPlatform.ChengQuan.Response;
using ShoppingMall.ContractModel.ThirdPlatform.Request;
using ShoppingMall.ContractModel.ThirdPlatform.Response;
using ShoppingMall.Service.ChengQuan;
using ShoppingMall.Service.HostCore.Filters;

namespace ShoppingMall.Service.HostCore.Controllers.ThirdPlatform
{
    /// <summary>
    /// 提供给第三方接口
    /// </summary>
    [ApiController]
    [OpenApiExceptionFilter]
    [Route("third")]
    public class OutOrderController : ControllerBase
    {
        /// <summary>
        /// 虚拟商品下单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        [HttpPost]
        [Route("virtual/order/submit")]
        public async Task<ResponseModel<VirtualSubmitForCQModel>> VirtualSubmit([FromBody] VirtualSubmitForCQRequest request)
        {
            return await CQOrderService.GetInstance.OrderSubmit(request);
        }

        /// <summary>
        /// 虚拟商品订单详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        [HttpPost]
        [Route("virtual/order/info")]
        public ResponseModel<GetOrderForCQModel> GetOrderInfo([FromBody] GetOrderForCQRequest request)
        {
            return CQOrderService.GetInstance.GetOrderInfo(request);
        }


       


    }
}

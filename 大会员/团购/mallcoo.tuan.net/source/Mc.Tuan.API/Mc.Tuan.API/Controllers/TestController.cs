using Mc.Mall.Code;
using Mc.Mall.Enum;
using Mc.Tuan.API.Util;
using Mc.Tuan.Service;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Tuan.API.Controllers
{
    [ApiController]
    [Route("Test")]
    public class TestController : ControllerBase
    {
        static Tuan.Util.Log _log = new Tuan.Util.Log(nameof(TestController));

        [HttpGet]
        [Route("Invoke")]
        public string Invoke()
        {
            return "OK";
        }

        [HttpGet]
        [Route("InvokeAsync")]
        public async Task<string> InvokeAsync()
        {
            return "OK";
        }


        [HttpGet]
        public string LogError(string error)
        {
            if (string.IsNullOrEmpty(error))
                error = "LogErrorTest";
            _log.Error(error);
            return "OK";
        }

        [HttpGet]
        public string LogException(string error)
        {
            if (string.IsNullOrEmpty(error))
                error = "LogErrorTest";

            Exception ex = new Exception(error);
            _log.Error(ex);
            return "OK";
        }

        /// <summary>
        /// 手动对一些异常的订单进行退款
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="channel"></param>
        /// <param name="orderId"></param>
        [HttpGet]
        public int ApplySystemRefundOrder(long mallId, int channel, string orderId)
        {
            OrderCommonService ordercommonService = new OrderCommonService();
            var order = ordercommonService.GetOrder(orderId);

            OrderRefundService orderrefundService = new OrderRefundService();
            var result = orderrefundService.ApplySystemRefundOrder(order, "异常支付，订单状态为" + order.OrderStatus.GetDesc(), channel);
            return result.Code;
        }

        /// <summary>
        /// 过期特定订单数据
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<int> ExpireOrder(string orderId)
        {
            OrderCommonService ordercommonService = new OrderCommonService();
            var result = await ordercommonService.ExpireOrderAsync(orderId, "支付超时");
            return result.Code;
        }

        /// <summary>
        /// 设置mallId
        /// </summary>
        /// <param name="mallIdFilter"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("mallIdFilter")]
        public string mallIdFilter(string mallIdFilter)
        {
            MutilMallFilter.setMall(mallIdFilter);
            return "success";
        }

    }
}

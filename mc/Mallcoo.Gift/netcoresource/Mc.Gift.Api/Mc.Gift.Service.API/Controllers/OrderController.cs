using Mc.Gift.ClientApp.ContractModel.order;
using Mc.Gift.ClientApp.Service;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Gift.Service.API.Controllers
{
    public class OrderController : BaseApiController
    {

        private OrderService orderService;

        public OrderController(OrderService _orderService)
        {
            orderService = _orderService;
        }

        [HttpPost]
        public async Task<OrderListResponse>  GetOrderList(OrderListRequest request) {
            if (request==null) {
                return new OrderListResponse()
                {
                    Code=0,
                    Message="参数异常"
                };
            }
            return await orderService.GetOrderList(request);
        }

    }
}

using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.Service.HostWeb.Models.Order;
using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ShoppingMall.ClientApp.Service.HostWeb.Controllers
{
    public class OrderApiController : BaseApiController
    {
        //private ReturnOrderService returnOrderService;
        //public OrderApiController()
        //{
        //    returnOrderService = new ReturnOrderService();
        //}
        /// <summary>
        /// 申请退款
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        //[HttpPost]
        //public ResponseModel<ReturnOrder> ApplyReturnOrder(OrderApiRequest request)
        //{
        //    return returnOrderService.ApplyReturnOrder(request.UID, request.MallID, request.OrderID, request.OrderDetailID, request.Quantity, "", "提货有效期已过，系统自动退款", true);
        //}

    }
}

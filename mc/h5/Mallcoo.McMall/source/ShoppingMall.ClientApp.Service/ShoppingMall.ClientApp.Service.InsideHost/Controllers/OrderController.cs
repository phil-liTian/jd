using Mallcoo.Lib.Enum;
using ShoppingMall.ClientApp.Service;
using ShoppingMall.ClientApp.ServiceModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ShoppingMall.ClientApp.Service.InsideHost.Controllers
{
    public class OrderController : ApiController
    {
        private OrderService orderService;

        public OrderController()
        {
            orderService = new OrderService();
        }

        #region 订单支付完成 OrderTradePayed
        ///// <summary>
        ///// 订单支付完成
        ///// </summary>
        ///// <param name="orderTradeNo"></param>
        ///// <param name="orderAmt"></param>
        ///// <param name="payType"></param>
        ///// <param name="payTradeNo"></param>
        //[HttpGet]
        //public ResponseModel OrderTradePayed(string orderTradeNo, decimal orderAmt, PayType payType, string payTradeNo)
        //{
        //    return orderService.OrderTradePayed(orderTradeNo, orderAmt, payType, payTradeNo);
        //}
        #endregion
    }
}

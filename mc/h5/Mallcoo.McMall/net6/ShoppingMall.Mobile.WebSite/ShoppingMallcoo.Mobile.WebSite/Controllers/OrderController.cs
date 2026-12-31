using Mc.Mobile.WebSite.Util.Filters;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ShoppingMall.Mobile.WebSite.Core.APIClient;
using ShoppingMall.Mobile.WebSite.Filters;
using ShoppingMall.Mobile.WebSite.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ShoppingMall.Mobile.WebSite.Controllers
{
    /// <summary>
    /// 订单
    /// </summary>
    [CheckLogin(businessSourceID: "3", businessSourceData: "Order")]
    public class OrderController : BaseController
    {
        #region 订单相关

        /// <summary>
        /// 订单支付结果
        /// </summary>
        /// <returns></returns>
        public ActionResult PayResult()
        {
            return View();
        }

        /// <summary>
        /// 我的订单列表
        /// </summary>
        /// <param name="orderType">查询状态：(0:全部，1：待付款，2：待发货，3：待收货，4：已收货，5：待评价)</param>
        /// <returns></returns>
        public ActionResult List(long? orderType = 0)
        {
            if (!orderType.HasValue)
            {
                orderType = 0;
            }
            ViewBag.orderType = orderType;
            return View();
        }

        /// <summary>
        /// 订单详情
        /// </summary>
        /// <param name="orderId">订单Id</param>
        /// <param name="orderTradeId">订单交易Id</param>
        /// <returns></returns>
        public ActionResult Detail(long? orderId, long? orderTradeId, string orderTradeNo = null)
        {
            ViewBag.OrderID = orderId;
            ViewBag.OrderTradeId = orderTradeId;
            ViewBag.OrderTradeNo = orderTradeNo;
            ViewBag.MallID = MallID;
            return View();
        }

        /// <summary>
        /// 查看卡信息
        /// </summary>
        /// <param name="orderNo">订单编号</param>
        /// <returns></returns>
        public ActionResult CardView(string orderNo)
        {
            ViewBag.orderNo = orderNo;
            return View();
        }

        #region 订单确认

        /// <summary>
        /// 订单确认
        /// </summary>
        /// <returns></returns>
        public ActionResult Confirm(string shoppingCartIdsStr = null, long? productId = null, string propertyValueIds = null, int? quantity = null, int? addrId = null, int? payType = null, string deliveryTypes = null)
        {
            ViewBag.Params = JsonConvert.SerializeObject(new
            {
                shoppingCartIdsStr = shoppingCartIdsStr,
                productId = productId,
                propertyValueIds = propertyValueIds,
                quantity = quantity,
                addrId = addrId,
                payType = payType,
                deliveryTypes = deliveryTypes
            });
            ViewBag.MallID = MallID;
            ViewBag.guid = Guid.NewGuid();
            return View();
        }

        #endregion

        #endregion

        #region 退款相关

        /// <summary>
        /// 申请退款（视图）
        /// </summary>
        /// <param name="orderId">订单Id</param>
        /// <param name="orderNo">订单编号</param>
        /// <returns></returns>
        public ActionResult ApplyRefund(long orderId,long orderDetailId)
        {
            ViewBag.orderId = orderId;
            ViewBag.orderDetailId = orderDetailId;
            
            return View();
        }

        /// <summary>
        /// 退款详情（视图）
        /// </summary>
        /// <param name="orderId">订单Id</param>
        /// <returns></returns>
        public ActionResult ApplyRefundDetail(long returnOrderId,long orderId)
        {
            ViewBag.returnOrderId = returnOrderId;
            ViewBag.orderId = orderId;
            return View();
        }

        #endregion

    }
}
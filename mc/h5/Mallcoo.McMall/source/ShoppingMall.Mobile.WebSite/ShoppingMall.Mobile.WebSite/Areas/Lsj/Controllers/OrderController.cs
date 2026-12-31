using Mc.Mobile.WebSite.Util.Filters;
using Newtonsoft.Json;
using ShoppingMall.Mobile.WebSite.Core.APIClient;
using ShoppingMall.Mobile.WebSite.Filters;
using System;
using System.Web.Mvc;

namespace ShoppingMall.Mobile.WebSite.Areas.Lsj.Controllers
{
    /// <summary>
    /// 订单
    /// </summary>
    [CheckLogin]
    public class OrderController : WebSite.Controllers.BaseController
    {
        #region 订单相关
        /// <summary>
        /// 我的订单列表
        /// </summary>
        /// <returns></returns>
        public ActionResult List()
        {
            ViewBag.MallID = MallID;
            return View();
        }

        /// <summary>
        /// 订单详情
        /// </summary>
        /// <param name="orderId">订单Id</param>
        /// <param name="orderTradeId">订单交易Id</param>
        /// <returns></returns>
        public ActionResult Detail(long? orderId, long? orderTradeId)
        {
            ViewBag.OrderID = orderId;
            ViewBag.OrderTradeId = orderTradeId;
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
        public ActionResult Confirm_v1(string shoppingCartIdsStr, long? productId, string propertyValueIds, int? quantity, int? addrId = null, int? payType = null, string deliveryTypes = null)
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
            //获取发票相关信息
            var res = UserClient.Invoice();
            if (res.Code == ClientApp.Code.CodeEnum.Success)
            {
                if (res.Data != null)
                    ViewBag.Data = JsonConvert.SerializeObject(res);
            }
            ViewBag.MallID = MallID;
            ViewBag.guid = Guid.NewGuid();

            //ViewBag.Data = MMallHelper.GetResponse(APIUrlConfig.User_Invoice, null);
            return View();
        }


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
            //获取发票相关信息
            var res = UserClient.Invoice();
            if (res.Code == ClientApp.Code.CodeEnum.Success)
            {
                if (res.Data != null)
                    ViewBag.Data = JsonConvert.SerializeObject(res);
            }
            ViewBag.MallID = MallID;
            ViewBag.guid = Guid.NewGuid();
            
            return View();
        }

        /// <summary>
        /// 订单确认
        /// </summary>
        /// <returns></returns>
        public ActionResult Confirm_v2(string shoppingCartIdsStr = null, long? productId = null, string propertyValueIds = null, int? quantity = null, int? addrId = null, int? payType = null, string deliveryTypes = null)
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
            //获取发票相关信息
            var res = UserClient.Invoice();
            if (res.Code == ClientApp.Code.CodeEnum.Success)
            {
                if (res.Data != null)
                    ViewBag.Data = JsonConvert.SerializeObject(res);
            }
            ViewBag.MallID = MallID;
            ViewBag.guid = Guid.NewGuid();

            //ViewBag.Data = MMallHelper.GetResponse(APIUrlConfig.User_Invoice, null);
            return View();
        }

        /// <summary>
        /// 订单确认
        /// </summary>
        /// <returns></returns>
        public ActionResult Confirm_v3(string shoppingCartIdsStr = null, long? productId = null, string propertyValueIds = null, int? quantity = null, int? addrId = null, int? payType = null, string deliveryTypes = null)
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
            //获取发票相关信息
            var res = UserClient.Invoice();
            if (res.Code == ClientApp.Code.CodeEnum.Success)
            {
                if (res.Data != null)
                    ViewBag.Data = JsonConvert.SerializeObject(res);
            }
            ViewBag.MallID = MallID;
            ViewBag.guid = Guid.NewGuid();

            //ViewBag.Data = MMallHelper.GetResponse(APIUrlConfig.User_Invoice, null);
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
        public ActionResult ApplyRefund(long orderId)
        {
            ViewBag.orderId = orderId;
            return View();
        }

        /// <summary>
        /// 退款详情（视图）
        /// </summary>
        /// <param name="orderId">订单Id</param>
        /// <returns></returns>
        public ActionResult ApplyRefundDetail(long orderId)
        {
            ViewBag.orderId = orderId;
            return View();
        }

        #endregion

    }
}
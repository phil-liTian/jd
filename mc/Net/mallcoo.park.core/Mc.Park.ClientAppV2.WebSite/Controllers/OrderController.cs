using Mc.Park.ClientApp.WebSite.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Park.ClientApp.WebSite.Controllers
{
    //[TracingLog]
    public class OrderController : BaseController
    {
        /// <summary>
        /// 缴费列表
        /// </summary>
        /// <returns></returns>
        public ActionResult List()
        {
            var verSionNumber = Client.APIClient.GetInstance.GetVerSionNumber(new Service.ContractModel.GetVerSionRequest() { MallID = MallID });
            if (verSionNumber.Data.VerSion == Enum.VerSionNumber.VerSion_3)
            {
                string url = WebConfig.SiteDomain_Park_WebSite.Replace("/a/park/", "/a/parking/") + MallID + "/order/list";
                return Redirect(url);
            }
            return View();
        }

        /// <summary>
        /// 订单详情
        /// </summary>
        /// <returns></returns>
        public ActionResult Details()
        {
            return View();
        }

        /// <summary>
        /// 订单详情
        /// </summary>
        /// <param name="orderid">这个参数是用来接收OrderTradeNo的，由于微信消息推送时参数传的OrderTradeNo</param>
        /// <returns></returns>
        public ActionResult Detail(string orderid)
        {
            var order = Client.APIClient.GetInstance.GetParkOrderDetail(new Service.ContractModel.GetParkOrderDetailRequest() { OrderTradeNo = orderid });
            if (order.Code == 1 || order.Data != null)
            {
                var verSionNumber = Client.APIClient.GetInstance.GetVerSionNumber(new Service.ContractModel.GetVerSionRequest() { MallID = MallID });
                if (verSionNumber.Data.VerSion == Enum.VerSionNumber.VerSion_3)
                {
                    string url = WebConfig.SiteDomain_Park_WebSite.Replace("/a/park/", "/a/parking/") + MallID + "/order/Details?orderid=" + order.Data.ID;
                    return Redirect(url);
                }
                else
                {
                    string url = WebConfig.SiteDomain_Park_WebSite + MallID + "/order/Details?orderid=" + order.Data.ID;
                    return Redirect(url);
                }
            }
            else
            {
                string url = WebConfig.SiteDomain_Park_WebSite + MallID + "/Error/Error?msg=order not found";
                return Redirect(url);
            }
        }
    }
}
using Mc.Mobile.WebSite.Util.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Mc.MemberPro.ClientApp.WebSite.Model;
using Microsoft.AspNetCore.Mvc;

namespace Mc.MemberPro.ClientApp.WebSite.Controllers
{
    public class OrderController : BaseController
    {
        /// <summary>
        /// 第三方平台跳转购买页面前的路由页面，可以直接跳转，或者路由到confirm页面
        /// </summary>
        /// <param name="orderIndexModel"></param>
        /// <returns></returns>
        public ActionResult Index(OrderIndexModel orderIndexModel)
        {
            //判断是否进入业务的宣传页【TODO：本期不做】
            //本期是直接进入确认购买页，后期将由各个业务的宣传页面，进入购买页

            return RedirectToAction("Confirm","Order", orderIndexModel);
        }

        /// <summary>
        /// 确认订单页
        /// </summary>
        /// <returns></returns>
        [CheckLogin(businessSourceID: "18", businessSourceData: "Confirm")]
        public ActionResult Confirm(OrderIndexModel orderIndexModel, string redeemCode ="")
        {
            if (string.IsNullOrEmpty(redeemCode))
            {
                ViewBag.redeemCode = redeemCode;
            }

            return View();
        }

        /// <summary>
        /// 订单支付完成页
        /// </summary>
        /// <returns></returns>
        public ActionResult PayResult(string orderNo,string redirectURL)
        {
            ViewBag.orderNo = orderNo;
            ViewBag.redirectURL = redirectURL;
            return View();
        }

        /// <summary>
        /// 查看付费会员协议
        /// </summary>
        /// <param name="name">协议名称</param>
        /// <returns></returns>
        public ActionResult Agreement()
        {
            return View();
        }
    }
}
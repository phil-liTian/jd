using Mc.Mobile.WebSite.Util.Filters;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.ClientApp.Code;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.Mobile.WebSite.Core.APIClient;
using ShoppingMall.Mobile.WebSite.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ShoppingMall.Mobile.WebSite.Controllers
{
    public class ExpressController : BaseController
    {
        /// <summary>
        /// 用户订单物流（视图）
        /// </summary>
        /// <param name="orderId">订单Id</param>
        /// <returns></returns>
        [CheckLogin(businessSourceID: "3", businessSourceData: "Express")]
        public ActionResult ExpressList(long orderId)
        {
            ViewBag.orderId = orderId;
            return View();
        }

        /// <summary>
        /// 用户订单物流（视图）
        /// </summary>
        /// <param name="orderId">订单Id</param>
        /// <returns></returns>
        [CheckLogin(businessSourceID: "3", businessSourceData: "Express")]
        public ActionResult ExpressListReturn(long returnOrderId,string eCompany,string eNumber)
        {
            ViewBag.returnOrderId = returnOrderId;
            ViewBag.eCompany = eCompany;
            ViewBag.eNumber = eNumber;
            return View();
        }


    }
}
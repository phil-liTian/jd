using Mc.Mobile.WebSite.Util;
using Mc.Park.ClientApp.WebSite.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using Mc.Park.ClientApp.WebSite.Util;

namespace Mc.Park.ClientApp.WebSite.Controllers
{
    public class OrderController : BaseController
    {
        /// <summary>
        /// 缴费列表
        /// </summary>
        /// <returns></returns>
        //[IsLogin(Order = 2)]
        [WXOCheck(Order = 1)]
        public async Task<ActionResult> List()
        {
            long uidItem = await GetUID();
            if (uidItem == 0)
            {
                string LoginUrl = string.Empty;
                if ((MallID == 10070 || MallID == 10570 || MallID == 10571) && WebConfig.SiteDomain_Park_WebSite.IndexOf("m-t") < 0)
                {
                    LoginUrl = $"{WebConfig.SiteDomain_Park_WebSite}{MallID}/data/index?act={HttpUtility.UrlEncode(WebConfig.SiteDomain_Park_WebSite + Request.GetRawUrl())}";
                }
                if (!string.IsNullOrWhiteSpace(LoginUrl))
                {
                    Response.Redirect(LoginUrl);
                    return View();
                }

            }
            ViewBag.UID = uidItem;
            int invoiceType = 0;
            try
            {
                var invoiceSet = await Client.APIClient.GetInstance.GetInvoiceSetAsync(new Service.ContractModel.GetInvoiceSetRequest() { MallID = MallID });
                if (invoiceSet.Code == 1)
                {
                    invoiceType = (int)invoiceSet.Data.InvoiceType;
                }
            }
            catch (Exception ex)
            {

            }
            ViewBag.invoiceType = invoiceType;
           return View();
        }

        /// <summary>
        /// 订单详情
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> Details()
        {
            long uidItem = await GetUID();
            ViewBag.UID = uidItem;
            return View();
        }

        /// <summary>
        /// 订单结果
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> PayResult()
        {
            long uidItem = await GetUID();
            ViewBag.UID = uidItem;
            return View();
        }
    }
}
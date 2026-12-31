using Mc.ClientUser.Auth.CacheClient;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Custom.ClientApp.WebSite.Controllers
{
    public class LeaseController : BaseController
    {
        public LeaseController(UserAuthClient _userAuthClient) : base(_userAuthClient)
        {
        }

        // GET: Lease
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult Index()
        {
            return View();
        }
        // GET: Lease
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult Agreement()
        {
            return View();
        }

        //物品列表
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async System.Threading.Tasks.Task<ActionResult> LeaseItemsList()
        {
            return View();
        }
        /// <summary>
        /// 支付结果
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async System.Threading.Tasks.Task<ActionResult> PayResult()
        {
            return View();
        }
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async System.Threading.Tasks.Task<ActionResult> PaymentResult()
        {
            return View();
        }
        /// <summary>
        /// 预约结果
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async System.Threading.Tasks.Task<ActionResult> ReserveResult()
        {
            return View();
        }
        /// <summary>
        /// 订单
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async System.Threading.Tasks.Task<ActionResult> LeaseOrdersList()
        {
            return View();
        }

        /// <summary>
        /// 支付选择页面
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async System.Threading.Tasks.Task<ActionResult> Payment()
        {
            return View();
        }

    }
}
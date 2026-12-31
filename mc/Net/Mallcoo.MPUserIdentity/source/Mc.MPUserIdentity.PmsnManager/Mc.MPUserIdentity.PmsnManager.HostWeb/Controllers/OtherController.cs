using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Mc.MPUserIdentity.PmsnManager.HostWeb.Controllers
{
    public class OtherController : BaseController
    {
        // GET: Other
        public ActionResult IndexError(int msgId=0)
        {
            string msg = "对不起，该页面您无权限访问！";
            if(msgId == 1)
            {
                msg = "开户前请先生成二维码";
            }else if(msgId==2)
            {
                msg = "开户用户信息不存在[老数据]";
            }
            ViewBag.Msg = msg;
            return View();
        }


        /// <summary>
        /// 权限错误
        /// </summary>
        /// <returns></returns>
        public ActionResult PermissionError(string callbackUrl)
        {
            if(string.IsNullOrEmpty(callbackUrl))
            {
                callbackUrl = Core.WebConfig.SiteDomain;
            }
            ViewBag.ToCallBackUrl = callbackUrl;
            return View();
        }
    }
}
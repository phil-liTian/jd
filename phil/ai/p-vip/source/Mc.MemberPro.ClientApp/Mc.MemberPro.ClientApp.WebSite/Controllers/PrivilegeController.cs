using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.MemberPro.ClientApp.WebSite.Controllers
{
    /// <summary>
    /// 付费会员权益
    /// </summary>
    public class PrivilegeController : BaseController
    {
        /// <summary>
        /// 权益详情
        /// </summary>
        /// <returns></returns>
        public ActionResult Detail()
        {
            return View();
        }

        /// <summary>
        /// 权益发放记录列表
        /// </summary>
        /// <returns></returns>
        public ActionResult RecordList()
        {
            return View();
        }
    }
}
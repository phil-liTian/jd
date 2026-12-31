using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace Mc.OpenPlatform.MP.WebSite.Controllers
{
    /// <summary>
    /// 权限控制器
    /// </summary>
    public class AuthorityController : BaseController
    {
        /// <summary>
        /// 接口权限管理页面
        /// </summary>
        /// <returns></returns>
        public ActionResult Index()
        {
            if(currentUser.IdentityType!= MPUserIdentity.Enum.CMSUserType.InnerUser)
            {
                Core.WebConfig.GotoError(1, "登录超时或没有此权限！");
            }
            return View();
        }
    }
}
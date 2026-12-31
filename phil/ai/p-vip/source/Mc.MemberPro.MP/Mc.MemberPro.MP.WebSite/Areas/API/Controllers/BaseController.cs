
using Mallcoo.AspNetCore.Tracing.Filters;
using Mallcoo.PMS.Client;
using Mc.MemberPro.MP.WebSite.Areas.API.Filters;
using Mc.MPUserIdentity.AuthService.Client.Auth;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;

namespace Mc.MemberPro.MP.WebSite.Areas.API.Controllers
{
    /// <summary>
    /// 基础控制器
    /// </summary>
    [Area("api")]
    [CheckLogin]
    [CheckMaint("YYSCPayingmember")]
    [ApiController]
    [Route("[area]/[controller]/[action]")]
    [Tracing]
    public class BaseController : Controller, Mc.MPUserIdentity.AuthService.Client.Auth.IAuthorize
    {
        #region 初始化

        /// <summary>
        /// 用户身份信息
        /// </summary>
        public IdentityContext Identity
        {
            get;
            set;
        } 

        #endregion
    }
}
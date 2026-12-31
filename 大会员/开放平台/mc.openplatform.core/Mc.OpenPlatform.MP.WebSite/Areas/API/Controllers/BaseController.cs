using Mc.MPUserIdentity.AuthService.Client.Auth;
using Mc.OpenPlatform.MP.WebSite.Areas.API.Filters;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;


namespace Mc.OpenPlatform.MP.WebSite.Areas.API.Controllers
{
    /// <summary>
    /// 基础控制器
    /// </summary>
    [CheckLogin]
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class BaseController : Controller, Mc.MPUserIdentity.AuthService.Client.Auth.IAuthorize
    {
        #region 初始化

        /// <summary>
        /// 用户身份信息
        /// </summary>
        public IdentityContext Identity { get; set; }

        #endregion
    }
}

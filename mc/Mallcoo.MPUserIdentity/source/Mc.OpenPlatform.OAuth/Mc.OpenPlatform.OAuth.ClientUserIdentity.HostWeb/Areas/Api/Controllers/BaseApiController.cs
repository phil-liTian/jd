using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.OAuth.ClientUserIdentity.HostWeb.Areas.Api.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace Mc.OpenPlatform.OAuth.ClientUserIdentity.HostWeb.Areas.Api.Controllers
{
    /// <summary>
    /// 接口父类
    /// </summary>
    [OperateLog]
    [RequestDataVerification]
    [ExceptionProcess]
    public class BaseApiController : ApiController
    {
        /// <summary>
        /// Web应用实体
        /// </summary>
        public WebApplication wa;

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public BaseApiController()
        {

        }
    }
}

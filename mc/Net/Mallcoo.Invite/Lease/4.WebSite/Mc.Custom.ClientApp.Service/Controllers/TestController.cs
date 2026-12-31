using Mc.Custom.ClientApp.Service.HostCore.Controllers;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Web.Http;

namespace Mc.Custom.ClientApp.Service.HostWeb.Controllers
{
    /// <summary>
    /// 健康检测
    /// </summary>
    public class TestController : BaseApiController
    {

        /// <summary>
        /// 点火及心跳支持
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public string Invoke()
        {
            return "OK";
        }

    }
}
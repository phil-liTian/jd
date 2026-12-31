using Mc.Invite.ClientApp.API.HostCore.Controllers;
using System.Net.Http;
using System.Web.Http;

namespace Mc.Invite.ClientApp.API.HostWeb.Controllers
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
        public IHttpActionResult Invoke()
        {
            return ResponseMessage(new HttpResponseMessage(System.Net.HttpStatusCode.OK) { Content = new StringContent("OK") });
        }

    }
}
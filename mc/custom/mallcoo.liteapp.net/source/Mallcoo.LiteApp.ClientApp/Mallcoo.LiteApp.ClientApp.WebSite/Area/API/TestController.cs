using Microsoft.AspNetCore.Mvc;

namespace Mallcoo.LiteApp.ClientApp.WebSite.Area.API
{
    /// <summary>
    /// Test
    /// </summary>
    public class TestController : ApiRouteControllerBase
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public string Invoke()
        {
            return "success";
        }
    }
}
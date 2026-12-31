using Mc.CacheEntity;
using Mc.ClientUser.Cache;
using Mc.Mall.ClientApp.API.HostCore.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Mall.ClientApp.API.HostCore.Controllers
{
    public class TestController : BaseApiController
    {
        [HttpGet]
        public string Invoke()
        {
            return "OK";
        }

        [HttpGet]
        public string Invoke2()
        {
            return "OK3";
        }

        public async Task<UserToken_CE> UserT2(string token)
        {
            UserToken_CE authToken = await UserTokenCache.Instance.GetAsync(token);
            return authToken;
        }
    }
}
 
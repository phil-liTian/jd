using Mc.Mobile.API.Util.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Tuan.API.Controllers
{
    public class APITest: BaseApiController
    {
        [HttpGet]
        [HttpPost]
        [CheckUserToken]
        public string CheckUser()
        {
            return "OK";
        }
    }
}

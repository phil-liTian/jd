using Mc.MPUserIdentity.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using WuYue.BI.Api.Util;

namespace WuYue.BI.Api.Controllers
{
    //public class TestController : BaseApiController
    //{
    //    [HttpPost]
    //    public List<PermissionsModel> Invoke()
    //    {
    //        var funcs = CheckLoginUtil.GetUserPermission();
    //        return funcs;
    //    }

    //}

    public class TestController : ApiController
    {
        //点火及心跳支持
        [HttpGet]
        public IHttpActionResult Invoke()
        {
            return ResponseMessage(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("OK") });
        }
    }
}

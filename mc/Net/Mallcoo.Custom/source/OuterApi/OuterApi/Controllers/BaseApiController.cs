using OuterApi.Filters;
using OuterApi.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace OuterApi.Controllers
{
    //[TracingLog]
    public class BaseApiController : ApiController
    {
        internal virtual async Task Init() { }
        public virtual object ParamError()
        {
            return new ResponseModelWithMessage()
            {
                Code = 0,
                Message = "参数异常",
            };
        }
    }
}

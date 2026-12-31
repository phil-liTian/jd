using ShoppingMall.ContractModel;
using ShoppingMall.Open.Business.Model.JD;
using ShoppingMall.Open.ExpressService.HostWeb.Filters;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ShoppingMall.Open.ExpressService.HostWeb.Controllers
{
    /// <summary>
    /// API请求基类
    /// </summary>
    ///[TracingLog]
    [ActionParamParseFilter]
    [ApiExceptionFilter]
    //[TracingLog]
    public class BaseApiController : ApiController
    {
        
    }
}
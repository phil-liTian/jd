using Newtonsoft.Json;
using ShoppingMall.Open.Business;
using ShoppingMall.Open.Business.JDSendFullTrace;
using ShoppingMall.Open.Business.Model.JDSendFullTrace;
using ShoppingMall.OpenService.Repository;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.Web.Http;

namespace ShoppingMall.Open.ExpressService.HostWeb.Controllers
{
    public class JDSendFullTraceController : ApiController
    {
        /// <summary>
        /// 全程跟踪回调接口
        /// </summary>
        [System.Web.Http.HttpPost]
        //[System.Web.Http.ActionName("FullTrace")]
        [System.Web.Http.Route("api/JDSendFullTrace/FullTrace")]
        public JDSendFullTraceResponse FullTrace(JDSendFullTraceRequest request)
        {
            return JDSendFullTraceBusiness.GetInstance.FullTrace(request);
        }
        
    }
}